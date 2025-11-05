using System;
using System.Threading;
using System.Threading.Tasks;
using BusinessLayer.DTOs.Wallet;
using BusinessLayer.Service.Interface;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;

namespace BusinessLayer.Service
{
    public class EscrowService : IEscrowService
    {
        private readonly IUnitOfWork _uow;
        public EscrowService(IUnitOfWork uow) { _uow = uow; }

        public async Task<OperationResult> PayEscrowAsync(string actorUserId, PayEscrowRequest req, CancellationToken ct = default)
        {
            if (req.GrossAmount <= 0) return new OperationResult { Status = "Fail", Message = "Số tiền không hợp lệ" };

            using var tx = await _uow.BeginTransactionAsync();

            var payerUserId = string.IsNullOrWhiteSpace(req.PayerStudentUserId) ? actorUserId : req.PayerStudentUserId;
            // Lấy ví payer và ví admin (system)
            var payerWallet = await _uow.Wallets.GetByUserIdAsync(payerUserId, ct) ?? new Wallet { UserId = payerUserId };
            var adminWallet = await _uow.Wallets.GetByUserIdAsync("Admin", ct) ?? new Wallet { UserId = "Admin" }; // tùy cách chỉ định System Wallet

            if (payerWallet.IsFrozen) return new OperationResult { Status = "Fail", Message = "Ví bị khóa" };
            if (payerWallet.Balance < req.GrossAmount) return new OperationResult { Status = "Fail", Message = "Số dư không đủ" };

            payerWallet.Balance -= req.GrossAmount;
            adminWallet.Balance += req.GrossAmount;

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = payerWallet.Id,
                Type = TransactionType.PayEscrow,
                Status = TransactionStatus.Succeeded,
                Amount = req.GrossAmount * -1,
                Note = $"Pay escrow for class {req.ClassId}"
            }, ct);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = adminWallet.Id,
                Type = TransactionType.EscrowIn,
                Status = TransactionStatus.Succeeded,
                Amount = req.GrossAmount,
                Note = $"Receive escrow for class {req.ClassId}",
                CounterpartyUserId = payerUserId
            }, ct);

            var esc = new Escrow
            {
                ClassId = req.ClassId,
                PayerUserId = payerUserId,
                TutorUserId = string.Empty, // có thể điền khi biết tutor lớp
                GrossAmount = req.GrossAmount,
                CommissionRate = req.CommissionRate,
                Status = EscrowStatus.Held
            };
            await _uow.Escrows.AddAsync(esc, ct);

            await _uow.SaveChangesAsync();
            await tx.CommitAsync();
            return new OperationResult { Status = "Ok" };
        }

        public async Task<OperationResult> ReleaseAsync(string adminUserId, ReleaseEscrowRequest req, CancellationToken ct = default)
        {
            var esc = await _uow.Escrows.GetByIdAsync(req.EscrowId, ct);
            if (esc == null) return new OperationResult { Status = "Fail", Message = "Escrow không tồn tại" };
            if (esc.Status != EscrowStatus.Held) return new OperationResult { Status = "Fail", Message = "Escrow không ở trạng thái Held" };

            using var tx = await _uow.BeginTransactionAsync();

            var adminWallet = await _uow.Wallets.GetByUserIdAsync(adminUserId, ct) ?? throw new InvalidOperationException("Admin wallet missing");
            var tutorWallet = await _uow.Wallets.GetByUserIdAsync(esc.TutorUserId, ct) ?? new Wallet { UserId = esc.TutorUserId };

            var commission = Math.Round(esc.GrossAmount * esc.CommissionRate, 2, MidpointRounding.AwayFromZero);
            var net = esc.GrossAmount - commission;

            if (adminWallet.Balance < net) return new OperationResult { Status = "Fail", Message = "Số dư admin không đủ" };

            adminWallet.Balance -= net;
            tutorWallet.Balance += net;

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = adminWallet.Id,
                Type = TransactionType.PayoutOut,
                Status = TransactionStatus.Succeeded,
                Amount = -net,
                Note = $"Release payout for escrow {esc.Id}",
                CounterpartyUserId = esc.TutorUserId
            }, ct);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = tutorWallet.Id,
                Type = TransactionType.PayoutIn,
                Status = TransactionStatus.Succeeded,
                Amount = net,
                Note = $"Payout received for escrow {esc.Id}",
                CounterpartyUserId = adminUserId
            }, ct);

            // Ghi sổ doanh thu (không đổi số dư)
            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = adminWallet.Id,
                Type = TransactionType.Commission,
                Status = TransactionStatus.Succeeded,
                Amount = commission,
                Note = $"Commission for escrow {esc.Id}",
                CounterpartyUserId = esc.PayerUserId
            }, ct);

            esc.Status = EscrowStatus.Released;
            esc.ReleasedAt = DateTime.UtcNow;

            await _uow.SaveChangesAsync();
            await tx.CommitAsync();
            return new OperationResult { Status = "Ok" };
        }

        public async Task<OperationResult> RefundAsync(string adminUserId, RefundEscrowRequest req, CancellationToken ct = default)
        {
            var esc = await _uow.Escrows.GetByIdAsync(req.EscrowId, ct);
            if (esc == null) return new OperationResult { Status = "Fail", Message = "Escrow không tồn tại" };
            if (esc.Status != EscrowStatus.Held) return new OperationResult { Status = "Fail", Message = "Chỉ refund khi Held" };

            using var tx = await _uow.BeginTransactionAsync();

            var adminWallet = await _uow.Wallets.GetByUserIdAsync(adminUserId, ct) ?? throw new InvalidOperationException("Admin wallet missing");
            var payerWallet = await _uow.Wallets.GetByUserIdAsync(esc.PayerUserId, ct) ?? new Wallet { UserId = esc.PayerUserId };

            if (adminWallet.Balance < esc.GrossAmount) return new OperationResult { Status = "Fail", Message = "Số dư admin không đủ" };

            adminWallet.Balance -= esc.GrossAmount;
            payerWallet.Balance += esc.GrossAmount;

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = adminWallet.Id,
                Type = TransactionType.RefundOut,
                Status = TransactionStatus.Succeeded,
                Amount = -esc.GrossAmount,
                Note = $"Refund escrow {esc.Id}",
                CounterpartyUserId = esc.PayerUserId
            }, ct);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = payerWallet.Id,
                Type = TransactionType.RefundIn,
                Status = TransactionStatus.Succeeded,
                Amount = esc.GrossAmount,
                Note = $"Refund received for escrow {esc.Id}",
                CounterpartyUserId = adminUserId
            }, ct);

            esc.Status = EscrowStatus.Refunded;
            esc.RefundedAt = DateTime.UtcNow;

            await _uow.SaveChangesAsync();
            await tx.CommitAsync();
            return new OperationResult { Status = "Ok" };
        }
    }
}


