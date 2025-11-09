using BusinessLayer.DTOs.Schedule.ScheduleEntry;
using BusinessLayer.Service.Interface;
using BusinessLayer.Service.Interface.IScheduleService;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction.Schedule;
using DataLayer.Repositories.GenericType.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.ScheduleService
{
    public class ScheduleViewService : IScheduleViewService
    {
        private readonly IScheduleUnitOfWork _uow;
        private readonly IStudentProfileService _studentProfileService;

        public ScheduleViewService(
            IScheduleUnitOfWork uow,
            IStudentProfileService studentProfileService)
        {
            _uow = uow;
            _studentProfileService = studentProfileService;
        }

        public async Task<IEnumerable<ScheduleEntryDto>> GetTutorScheduleAsync(string tutorId, DateTime startDate, DateTime endDate)
        {
            //  startDate, endDate to UTC, endDate is full day
            var startUtc = startDate.Date.ToUniversalTime();
            // endDate ưill be 00:00 the next day in UTC
            var endUtc = endDate.Date.AddDays(1).ToUniversalTime();

            var scheduleEntries = await _uow.ScheduleEntries.GetAllAsync(
                filter: se => se.TutorId == tutorId &&
                             se.DeletedAt == null &&          // Take only active entries
                             se.StartTime < endUtc &&       // Logic Overlap
                             se.EndTime > startUtc,
                includes: query => query.Include(se => se.Lesson)
                                        .OrderBy(se => se.StartTime) // Query sorted by StartTime
            );

            // Map DTO
            return scheduleEntries.Select(se => new ScheduleEntryDto
            {
                Id = se.Id,
                TutorId = se.TutorId,
                StartTime = se.StartTime, // Return to UTC
                EndTime = se.EndTime,     // Return to UTC
                EntryType = se.EntryType,
                LessonId = se.LessonId,
                ClassId = se.Lesson?.ClassId,
                Title = se.EntryType == EntryType.LESSON ? se.Lesson?.Title : "Lịch rảnh"
            });
        }

        public async Task<IEnumerable<ScheduleEntryDto>> GetStudentScheduleAsync(string studentUserId, DateTime startDate, DateTime endDate)
        {
            // 1. Lấy StudentProfileId từ UserId (từ token)
            var studentProfileId = await _studentProfileService.GetStudentProfileIdByUserIdAsync(studentUserId);
            if (studentProfileId == null)
                throw new UnauthorizedAccessException("Tài khoản học sinh không hợp lệ.");

            // 2. Chuyển đổi thời gian
            var startUtc = startDate.Date.ToUniversalTime();
            var endUtc = endDate.Date.AddDays(1).ToUniversalTime();

            // 3. Query lịch tổng (ScheduleEntry)
            // Bắt đầu từ ScheduleEntry, join ngược về ClassAssign để lọc theo StudentProfileId
            var scheduleEntries = await _uow.ScheduleEntries.GetAllAsync(
                filter: se =>
                    se.DeletedAt == null &&
                    se.EntryType == EntryType.LESSON && // Học sinh chỉ xem được LESSON
                    se.StartTime < endUtc &&
                    se.EndTime > startUtc &&
                    // Check xem Lesson này có thuộc Class mà học sinh đã Assign không
                    se.Lesson.Class.ClassAssigns.Any(ca => ca.StudentId == studentProfileId),

                includes: query => query
                    .Include(se => se.Lesson) // Join Lesson (để lấy Title, ClassId)
                        .ThenInclude(l => l.Class) // Join Class (để join ClassAssigns)
                            .ThenInclude(c => c.ClassAssigns) // Join ClassAssigns
                    .OrderBy(se => se.StartTime) // Sắp xếp
            );

            // 4. Map sang DTO (đã bao gồm các trường mới)
            return scheduleEntries.Select(se => new ScheduleEntryDto
            {
                Id = se.Id,
                TutorId = se.TutorId,
                StartTime = se.StartTime,
                EndTime = se.EndTime,
                EntryType = se.EntryType,
                LessonId = se.LessonId,
                ClassId = se.Lesson?.ClassId, // Lấy từ Lesson
                Title = se.Lesson?.Title      // Lấy từ Lesson
            });
        }
    }

}
