using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Schedule.RecurringSchedule
{
    public class ClassDto
    {
        public string Id { get; set; } = null!;
        public string TutorId { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string SubjectId { get; set; } = null!;
        public int TotalSessions { get; set; }
        public string EducationLevelId { get; set; } = null!;
        public decimal Price { get; set; }
        public string Status { get; set; } = null!; // e.g., "PENDING"
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Trả về các quy tắc đã tạo
        public List<RecurringScheduleRuleDto> ScheduleRules { get; set; } = new List<RecurringScheduleRuleDto>();
    }

}
