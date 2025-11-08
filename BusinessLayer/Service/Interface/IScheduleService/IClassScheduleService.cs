using BusinessLayer.DTOs.Schedule.Class;
using BusinessLayer.DTOs.Schedule.ClassSchedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface.IScheduleService
{
    public interface IClassScheduleService
    {
        Task<ClassDto> CreateRecurringClassScheduleAsync(string tutorId, CreateClassScheduleDto createDto);

        // === GET ===
        Task<ClassDto?> GetClassByIdAsync(string classId);
        Task<IEnumerable<ClassDto>> GetAvailableClassesAsync(); // Student
        Task<IEnumerable<ClassDto>> GetMyClassesAsync(string tutorUserId); // Tutor

        // === PUT ===
        Task<ClassDto?> UpdateClassAsync(string tutorUserId, string classId, UpdateClassDto dto);
        Task<bool> UpdateClassScheduleAsync(string tutorUserId, string classId, UpdateClassScheduleDto dto);

        // === DELETE ===
        Task<bool> DeleteClassAsync(string tutorUserId, string classId);
    }
}
