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

    public enum StatusAccount
    {
        Active,
        Blocked,
        Pending
    }

    public enum OtpPurpose
    {
        Register,
        ResetPassword
    }
}
