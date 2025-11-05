using BusinessLayer.DTOs.Schedule.ScheduleEntry;
using BusinessLayer.Service.Interface.IScheduleService;
using DataLayer.Entities;
using DataLayer.Repositories.GenericType.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.ScheduleService
{
    public class ScheduleViewService : IScheduleViewService
    {
        private readonly IGenericRepository<ScheduleEntry> _scheduleEntryRepository;

        public ScheduleViewService(IGenericRepository<ScheduleEntry> scheduleEntryRepository)
        {
            _scheduleEntryRepository = scheduleEntryRepository;
        }

        public async Task<IEnumerable<ScheduleEntryDto>> GetTutorScheduleAsync(string tutorId, DateTime startDate, DateTime endDate)
        {
            //  startDate, endDate to UTC, endDate is full day
            var startUtc = startDate.Date.ToUniversalTime();
            // endDate ưill be 00:00 the next day in UTC
            var endUtc = endDate.Date.AddDays(1).ToUniversalTime();

            var scheduleEntries = await _scheduleEntryRepository.GetAllAsync(
                filter: se => se.TutorId == tutorId &&
                             se.DeletedAt == null &&          // Take only active entries
                             se.StartTime < endUtc &&       // Logic Overlap
                             se.EndTime > startUtc,
                includes: query => query.OrderBy(se => se.StartTime) // Query sorted by StartTime
            );

            // Map DTO
            return scheduleEntries.Select(se => new ScheduleEntryDto
            {
                Id = se.Id,
                TutorId = se.TutorId,
                StartTime = se.StartTime, // Return to UTC
                EndTime = se.EndTime,     // Return to UTC
                EntryType = se.EntryType.ToString(),
                // RelatedId = se.EntryType == "LESSON" ? se.LessonId : se.BlockId
            });
        }
    }

}
