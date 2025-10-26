using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Admin.Parent
{
    public class CreateChildRequest
    {
        public string? Username { get; set; }         // Tên hiển thị cho con
        public string? Email { get; set; }            // optional
        public string? Phone { get; set; }            // optional
        public string? Address { get; set; }          // optional
        public string? EducationLevelId { get; set; } // optional
        public string? PreferredSubjects { get; set; }// optional
        public string? Relationship { get; set; }     // "Con"
        public string? InitialPassword { get; set; }  // optional: nếu không, auto-gen
    }

    public class LinkExistingChildRequest
    {
        // public string? StudentUserId { get; set; } // Ưu tiên link theo Id
        public string? StudentEmail { get; set; }  // hoặc theo Email
        public string? Relationship { get; set; }
    }

    public class UpdateChildRequest
    {
        public string? Username { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? EducationLevelId { get; set; }
        public string? PreferredSubjects { get; set; }
    }

    public class ChildListItemDto
    {
        public string StudentId { get; set; } = default!;
        public string StudentUserId { get; set; } = default!;
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime CreateDate { get; set; }
        public string? Relationship { get; set; }
        public string? EducationLevelId { get; set; }
        public string? EducationLevelName { get; set; }
    }

    public class ChildDetailDto
    {
        public string StudentId { get; set; } = default!;
        public string StudentUserId { get; set; } = default!;
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }

        public string? EducationLevelId { get; set; }
        public string? EducationLevelName { get; set; }
        public string? PreferredSubjects { get; set; }

        public string? Relationship { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
