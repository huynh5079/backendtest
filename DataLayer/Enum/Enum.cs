using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Enum
{
    public enum Gender
    {
        Male,
        Female
    }

    public enum UploadContext
    {
        Avatar,
        Certificate,        // Chứng chỉ gia sư
        IdentityDocument,   // CCCD/CMND
        Material,           // Tài liệu học tập
        LessonVideo         // Video bài học
    }

    public enum AccountStatus
    {
        Active,             // Đang hoạt động
        PendingApproval,    // Chờ duyệt (Tutor sau đăng ký)
        Rejected,           // Bị từ chối (Tutor)
        Banned              // Bị khóa (ban)
    }

    public enum ReviewStatus
    {
        Pending,            // mặc định sau khi đăng ký (đang chờ duyệt)
        NeedsProvideInfor,  // yêu cầu bổ sung hồ sơ
        Approved,           // đã duyệt
        Rejected            // đã từ chối
    }

    public enum OtpPurpose
    {
        Register,
        ResetPassword
    }

    public enum PaymentStatus
    {
        Pending,
        Paid
    }

    public enum ApprovalStatus
    {
        Pending,
        Approved
    }

    public enum AttendanceStatus
    {
        Present,       // Có mặt
        Late,          // Đi trễ
        Absent,        // Vắng
        Excused        // Vắng có phép
    }

    public enum TransactionStatus
    {
        Pending,    // đang chờ xử lý (ít dùng trong flow hiện tại)
        Succeeded,  // giao dịch thành công và đã ghi sổ
        Failed      // giao dịch thất bại (không ghi sổ số dư)
    }

    public enum TransactionType
    {
        Credit,       // nạp tiền vào ví (tăng số dư)
        Debit,        // rút tiền khỏi ví (giảm số dư)
        TransferIn,   // nhận chuyển tiền từ ví khác
        TransferOut,  // chuyển tiền sang ví khác
        // Escrow flow
        PayEscrow,    // payer trả vào escrow (ghi âm ở ví payer)
        EscrowIn,     // ví admin nhận tiền escrow (ghi dương)
        PayoutOut,    // ví admin chi trả cho tutor phần Net (ghi âm)
        PayoutIn,     // ví tutor nhận thanh toán Net (ghi dương)
        RefundOut,    // ví admin hoàn tiền cho payer (ghi âm)
        RefundIn,     // ví payer nhận tiền hoàn (ghi dương)
        Commission    // ghi nhận hoa hồng (doanh thu) không thay đổi số dư
    }

    public enum EscrowStatus
    {
        Held,      // đã thu Gross, đang giữ (chưa chi trả tutor)
        Released,  // đã giải ngân cho tutor (đã ghi nhận hoa hồng)
        Refunded   // đã hoàn trả lại payer (chỉ khi còn Held)
    }
}
