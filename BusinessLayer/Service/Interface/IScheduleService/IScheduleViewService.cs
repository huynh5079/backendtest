using BusinessLayer.DTOs.Schedule.ScheduleEntry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface.IScheduleService
{
    public interface IScheduleViewService
    {
        // Get a tutor's schedule entries between startDate and endDate
        Task<IEnumerable<ScheduleEntryDto>> GetTutorScheduleAsync(string tutorId, DateTime startDate, DateTime endDate);
    }
}
