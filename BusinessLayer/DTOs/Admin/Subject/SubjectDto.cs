using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Admin.Subject
{
    public class SubjectDto
    {
        public string Id { get; set; } = default!;
        public string? SubjectName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateSubjectRequest
    {
        [Required, MinLength(2), MaxLength(100)]
        public string SubjectName { get; set; } = default!;
    }

    public class UpdateSubjectRequest
    {
        [Required, MinLength(2), MaxLength(100)]
        public string SubjectName { get; set; } = default!;
    }
}
