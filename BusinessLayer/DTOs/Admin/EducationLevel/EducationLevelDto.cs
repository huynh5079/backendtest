using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Admin.EducationLevel
{
    public class EducationLevelDto
    {
        public string Id { get; set; } = default!;
        public string? LevelName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateEducationLevelRequest
    {
        [Required, MinLength(2), MaxLength(100)]
        public string LevelName { get; set; } = default!;
    }

    public class UpdateEducationLevelRequest
    {
        [Required, MinLength(2), MaxLength(100)]
        public string LevelName { get; set; } = default!;
    }
}
