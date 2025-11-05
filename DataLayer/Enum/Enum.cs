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
}
