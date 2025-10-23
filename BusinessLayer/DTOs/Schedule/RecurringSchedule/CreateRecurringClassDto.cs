using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Schedule.RecurringSchedule
{
    public class CreateRecurringClassDto
    {
        [Required(ErrorMessage = "Tiêu đề lớp học là bắt buộc.")]
        [MaxLength(255)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Môn học là bắt buộc.")]
        public string SubjectId { get; set; } = null!;

        [Required(ErrorMessage = "Tổng số buổi học là bắt buộc.")]
        [Range(1, 50, ErrorMessage = "Số buổi học phải từ 1 đến 50.")]
        public int TotalSessions { get; set; }

        [Required(ErrorMessage = "Trình độ (Education Level) là bắt buộc.")]
        public string EducationLevelId { get; set; } = null!;

        [Required(ErrorMessage = "Giá tiền (Price) là bắt buộc.")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá tiền không thể âm.")]
        public decimal Price { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Phải có ít nhất một lịch học lặp lại.")]
        public List<RecurringScheduleRuleDto> ScheduleRules { get; set; } = new List<RecurringScheduleRuleDto>();
    }

    // DTO con này định nghĩa 1 quy tắc, tương ứng 1 dòng trong bảng RecurringSchedule
    public class RecurringScheduleRuleDto
    {
        [Required(ErrorMessage = "Ngày trong tuần là bắt buộc.")]
        public DayOfWeek DayOfWeek { get; set; } // Dùng Enum DayOfWeek (e.g., 0 = Sunday, 1 = Monday)

        [Required(ErrorMessage = "Giờ bắt đầu là bắt buộc.")]
        public TimeOnly StartTime { get; set; } // Dùng TimeOnly cho kiểu 'time' của SQL Server

        [Required(ErrorMessage = "Giờ kết thúc là bắt buộc.")]
        public TimeOnly EndTime { get; set; }
    }
}