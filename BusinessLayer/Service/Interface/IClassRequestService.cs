using BusinessLayer.DTOs.ClassRequest;
using DataLayer.Entities;

namespace BusinessLayer.Service.Interface;

public interface IClassRequestService
{
    Task<ClassRequestResponseDto?> CreateClassRequestAsync(CreateClassRequestDto dto);
    Task<ClassRequestResponseDto?> GetClassRequestByIdAsync(string id);
    Task<IEnumerable<ClassRequestResponseDto>> GetAllClassRequestsAsync();
    Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByStudentIdAsync(string studentId);
    Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByTutorIdAsync(string tutorId);
    Task<ClassRequestResponseDto?> UpdateClassRequestAsync(UpdateClassRequestDto dto);
    Task<bool> DeleteClassRequestAsync(string id);
    Task<bool> UpdateClassRequestStatusAsync(string id, string status);
    Task<bool> CancelClassRequestAsync(string id);
}
