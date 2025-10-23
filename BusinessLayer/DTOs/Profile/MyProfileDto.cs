using BusinessLayer.DTOs.Media;
using DataLayer.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Profile
{
    public class MyProfileDto
    {
        // Common user fields (không show Id)
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public Gender? Gender { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Role { get; set; } = default!;
        public string? AvatarUrl { get; set; }

        // Student-only
        public string? StudentEducationLevel { get; set; }
        public string? StudentPreferredSubjects { get; set; }

        // Parent-only
        public string? ParentRelationship { get; set; }
        public string? LinkedStudentUsername { get; set; }

        // Tutor-only
        public string? TutorBio { get; set; }
        public string? TutorEducationLevel { get; set; }
        public string? TutorUniversity { get; set; }
        public string? TutorMajor { get; set; }
        public int? TutorExperienceYears { get; set; }
        public string? TutorTeachingSubjects { get; set; }
        public string? TutorTeachingLevel { get; set; }
        public string? TutorSpecialSkills { get; set; }

        // Media
        public List<MediaItemDto> IdentityDocuments { get; set; } = new();
        public List<MediaItemDto> Certificates { get; set; } = new();
    }
}
