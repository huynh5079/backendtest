using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Admin.Directory
{
    public class AdminListDtos
    {
        public class TutorListItemDto
        {
            public string TutorId { get; set; } = default!;
            public string? Username { get; set; }
            public string Email { get; set; } = default!;
            public string Status { get; set; } = default!; // from AccountStatus enum -> .ToString()
            public bool IsBanned { get; set; }
            public DateTime CreateDate { get; set; }
        }

        public class StudentListItemDto
        {
            public string StudentId { get; set; } = default!;
            public string? Username { get; set; }
            public string Email { get; set; } = default!;
            public bool IsBanned { get; set; }
            public DateTime CreateDate { get; set; }
        }

        public class ParentListItemDto
        {
            public string ParentId { get; set; } = default!;
            public string? Username { get; set; }
            public string Email { get; set; } = default!;
            public bool IsBanned { get; set; }
            public DateTime CreateDate { get; set; }
        }

        public class AdminStudentDetailDto
        {
            public string StudentId { get; set; } = default!;
            public string? Username { get; set; }
            public string Email { get; set; } = default!;
            public bool IsBanned { get; set; }
            public DateTime CreateDate { get; set; }

            public string? EducationLevelId { get; set; }
            public string? PreferredSubjects { get; set; }
            public string? Phone { get; set; }
            public string? Address { get; set; }
            public string? Gender { get; set; }
            public DateTime? DateOfBirth { get; set; }
        }

        public class AdminParentDetailDto
        {
            public string ParentId { get; set; } = default!;
            public string? Username { get; set; }
            public string Email { get; set; } = default!;
            public bool IsBanned { get; set; }
            public DateTime CreateDate { get; set; }

            public string? Relationship { get; set; }
            public string? Phone { get; set; }
            public string? Address { get; set; }
            public string? Gender { get; set; }
            public DateTime? DateOfBirth { get; set; }

            // Thông tin học sinh liên kết (nếu có)
            public string? LinkedStudentId { get; set; }
            public string? LinkedStudentUsername { get; set; }
            public string? LinkedStudentEmail { get; set; }
        }

        // Page DTOs (optional)
        public class AdminStudentListPageDto
        {
            public IEnumerable<StudentListItemDto> Data { get; set; } = new List<StudentListItemDto>();
            public int TotalCount { get; set; }
            public int Page { get; set; }
            public int PageSize { get; set; }
        }

        public class AdminParentListPageDto
        {
            public IEnumerable<ParentListItemDto> Data { get; set; } = new List<ParentListItemDto>();
            public int TotalCount { get; set; }
            public int Page { get; set; }
            public int PageSize { get; set; }
        }
    }
}
