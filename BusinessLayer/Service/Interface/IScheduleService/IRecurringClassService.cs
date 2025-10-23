using BusinessLayer.DTOs.Schedule.RecurringSchedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface.IScheduleService
{
    public interface IRecurringClassService
    {
        Task<ClassDto> CreateRecurringClassAsync(string tutorId, CreateRecurringClassDto createDto);
    }
}
