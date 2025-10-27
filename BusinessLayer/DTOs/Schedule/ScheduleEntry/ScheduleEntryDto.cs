using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Schedule.ScheduleEntry
{
    public class ScheduleEntryDto
    {
        public string Id { get; set; } = null!;
        public string TutorId { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string EntryType { get; set; } = null!; // "LESSON" or "BLOCK"
        // public string? RelatedId { get; set; } // Tùy chọn: return LessonId or BlockId
    }
}
