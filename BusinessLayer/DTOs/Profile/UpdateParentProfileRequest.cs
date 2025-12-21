using DataLayer.Enum;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Profile
{
    public class UpdateParentProfileRequest
    {
        public string? Username { get; set; }
        public string? Phone { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public DateOnly? DateOfBirth { get; set; }

        // Parent fields
        public string? Relationship { get; set; }

        // Files
        public IFormFile? AvatarFile { get; set; }
    }
}
