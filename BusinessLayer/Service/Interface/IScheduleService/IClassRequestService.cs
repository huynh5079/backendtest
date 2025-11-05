using BusinessLayer.DTOs.Schedule.ClassRequest;
using DataLayer.Entities;

namespace BusinessLayer.Service.Interface.IScheduleService
{
    public interface IClassRequestService
    {
        Task<ClassRequestResponseDto?> CreateClassRequestAsync(CreateClassRequestDto dto);
        Task<ClassRequestResponseDto?> GetClassRequestByIdAsync(string id);
        Task<IEnumerable<ClassRequestResponseDto>> GetAllClassRequestsAsync();
        Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByStudentIdAsync(string studentId);
        Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByTutorIdAsync(string tutorId);
        Task<(IEnumerable<ClassRequestResponseDto> Data, int TotalCount)> GetClassRequestsWithPaginationAsync(
            int page,
            int pageSize,
            string? status = null,
            string? studentId = null,
            string? tutorId = null,
            string? subjectId = null,
            string? educationLevelId = null,
            string? mode = null,
            string? scheduleContains = null,
            string? locationContains = null);
        Task<ClassRequestResponseDto?> UpdateClassRequestAsync(UpdateClassRequestDto dto);
        Task<bool> DeleteClassRequestAsync(string id);
        Task<bool> UpdateClassRequestStatusAsync(string id, string status);
        Task<bool> CancelClassRequestAsync(string id);
        Task<(bool Success, string Message)> ValidateEditPermissionAsync(string id);
        Task<(bool Success, string Message)> ValidateCancelPermissionAsync(string id);
        Task<int> ExpireClassRequestsAsync();
    }
}