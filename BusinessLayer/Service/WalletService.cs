using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BusinessLayer.DTOs.Wallet;
using BusinessLayer.Service.Interface;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Service
{
    public class WalletService : IWalletService
    {
        private readonly IUnitOfWork _uow;

        public WalletService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // Controller gọi GetMyWalletAsync → alias sang GetOrCreate
        public async Task<Wallet> GetMyWalletAsync(string userId, CancellationToken ct = default)
        {
            var w = await _uow.Wallets.GetByUserIdAsync(userId, ct);
            if (w != null) return w;

            w = new Wallet { UserId = userId, Balance = 0m, Currency = "VND", IsFrozen = false };
            await _uow.Wallets.AddAsync(w, ct);
            await _uow.SaveChangesAsync();
            return w;
        }

        public async Task<(System.Collections.Generic.IEnumerable<Transaction> items, int total)>
            GetMyTransactionsAsync(string userId, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var wallet = await GetMyWalletAsync(userId, ct);
            var (items, total) = await _uow.Transactions.GetByWalletIdAsync(wallet.Id, pageNumber, pageSize, ct);
            return (items, total);
        }

        public async Task<OperationResult> DepositAsync(string userId, decimal amount, string? note, CancellationToken ct = default)
        {
            if (amount <= 0) return new OperationResult { Status = "Fail", Message = "Amount must be > 0" };

            using var tx = await _uow.BeginTransactionAsync();

            var wallet = await GetMyWalletAsync(userId, ct);
            if (wallet.IsFrozen) return new OperationResult { Status = "Fail", Message = "Wallet is frozen" };

            wallet.Balance += amount;
            
            // Attach wallet để EF track changes (vì GetByUserIdAsync dùng AsNoTracking)
            await _uow.Wallets.Update(wallet);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = wallet.Id,
                Type = TransactionType.Credit,
                Status = TransactionStatus.Succeeded,
                Amount = amount,
                Note = note
            }, ct);

            try
            {
                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return new OperationResult { Status = "Ok" };
            }
            catch (DbUpdateConcurrencyException)
            {
                return new OperationResult { Status = "Fail", Message = "Conflict, please retry" };
            }
        }

        public async Task<OperationResult> WithdrawAsync(string userId, decimal amount, string? note, CancellationToken ct = default)
        {
            if (amount <= 0) return new OperationResult { Status = "Fail", Message = "Amount must be > 0" };

            using var tx = await _uow.BeginTransactionAsync();

            var wallet = await GetMyWalletAsync(userId, ct);
            if (wallet.IsFrozen) return new OperationResult { Status = "Fail", Message = "Wallet is frozen" };
            if (wallet.Balance < amount) return new OperationResult { Status = "Fail", Message = "Insufficient balance" };

            wallet.Balance -= amount;
            
            // Attach wallet để EF track changes
            await _uow.Wallets.Update(wallet);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = wallet.Id,
                Type = TransactionType.Debit,
                Status = TransactionStatus.Succeeded,
                Amount = amount,
                Note = note
            }, ct);

            try
            {
                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return new OperationResult { Status = "Ok" };
            }
            catch (DbUpdateConcurrencyException)
            {
                return new OperationResult { Status = "Fail", Message = "Conflict, please retry" };
            }
        }

        public async Task<OperationResult> TransferAsync(string fromUserId, string toUserId, decimal amount, string? note, CancellationToken ct = default)
        {
            if (fromUserId == toUserId) return new OperationResult { Status = "Fail", Message = "Cannot transfer to yourself" };
            if (amount <= 0) return new OperationResult { Status = "Fail", Message = "Amount must be > 0" };

            using var tx = await _uow.BeginTransactionAsync();

            var from = await GetMyWalletAsync(fromUserId, ct);
            var to = await GetMyWalletAsync(toUserId, ct);

            if (from.IsFrozen) return new OperationResult { Status = "Fail", Message = "Sender wallet is frozen" };
            if (to.IsFrozen) return new OperationResult { Status = "Fail", Message = "Receiver wallet is frozen" };
            if (from.Balance < amount) return new OperationResult { Status = "Fail", Message = "Insufficient balance" };

            from.Balance -= amount;
            to.Balance += amount;
            
            // Attach wallets để EF track changes
            await _uow.Wallets.Update(from);
            await _uow.Wallets.Update(to);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = from.Id,
                Type = TransactionType.TransferOut,
                Status = TransactionStatus.Succeeded,
                Amount = amount,
                Note = note,
                CounterpartyUserId = toUserId
            }, ct);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = to.Id,
                Type = TransactionType.TransferIn,
                Status = TransactionStatus.Succeeded,
                Amount = amount,
                Note = note,
                CounterpartyUserId = fromUserId
            }, ct);

            try
            {
                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return new OperationResult { Status = "Ok" };
            }
            catch (DbUpdateConcurrencyException)
            {
                return new OperationResult { Status = "Fail", Message = "Conflict, please retry" };
            }
        }

        public async Task<OperationResult> DepositForStudentAsync(string payerUserId, string studentUserId, decimal amount, string? note, CancellationToken ct = default)
        {
            if (amount <= 0) return new OperationResult { Status = "Fail", Message = "Amount must be > 0" };

            using var tx = await _uow.BeginTransactionAsync();

            var studentWallet = await GetMyWalletAsync(studentUserId, ct);
            if (studentWallet.IsFrozen) return new OperationResult { Status = "Fail", Message = "Student wallet is frozen" };

            studentWallet.Balance += amount;
            
            // Attach wallet để EF track changes
            await _uow.Wallets.Update(studentWallet);

            await _uow.Transactions.AddAsync(new Transaction
            {
                WalletId = studentWallet.Id,
                Type = TransactionType.Credit,
                Status = TransactionStatus.Succeeded,
                Amount = amount,
                Note = string.IsNullOrWhiteSpace(note) ? $"Topup by parent {payerUserId}" : note,
                CounterpartyUserId = payerUserId
            }, ct);

            try
            {
                await _uow.SaveChangesAsync();
                await tx.CommitAsync();
                return new OperationResult { Status = "Ok" };
            }
            catch (DbUpdateConcurrencyException)
            {
                return new OperationResult { Status = "Fail", Message = "Conflict, please retry" };
            }
        }
    }
}
