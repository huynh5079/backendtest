using BusinessLayer.DTOs.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Admin.TutorProfileApproval
{
    // Chi tiết 1 hồ sơ
    public class TutorReviewDetailDto
    {
        public string UserId { get; set; } = default!;
        public string TutorProfileId { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? UserName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Bio { get; set; }
        public string? ExperienceDetails { get; set; }
        public string? University { get; set; }
        public string? Major { get; set; }
        public string? EducationLevel { get; set; }
        public int? TeachingExperienceYears { get; set; }
        public string? TeachingSubjectsCsv { get; set; }
        public string? TeachingLevelCsv { get; set; }
        public string Status { get; set; } = default!; // từ User.Status
        public string? ReviewStatus { get; set; } // từ TutorProfile.ReviewStatus
        public string? RejectReason { get; set; } // từ TutorProfile.RejectReason
        public string? ProvideNote { get; set; }  // từ TutorProfile.ProvideNote

        // Tệp kèm: CCCD (chỉ xem), Certificates
        public List<MediaItemDto> IdentityDocuments { get; set; } = new();
        public List<MediaItemDto> Certificates { get; set; } = new();
    }
}
