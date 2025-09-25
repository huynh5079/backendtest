using BusinessLayer.DTOs.ClassRequest;
using BusinessLayer.Service.Interface;
using DataLayer.Entities;
using DataLayer.Repositories.GenericType.Abstraction;
using System;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessLayer.Service;

public class ClassRequestService : IClassRequestService
{
    private readonly IGenericRepository<ClassRequest> _classRequestRepository;
    private readonly IGenericRepository<StudentProfile> _studentRepository;
    private readonly IGenericRepository<TutorProfile> _tutorRepository;
    private readonly IGenericRepository<Subject> _subjectRepository;
    private readonly IGenericRepository<EducationLevel> _educationLevelRepository;
    private readonly TpeduContext _context;

    public ClassRequestService(
        IGenericRepository<ClassRequest> classRequestRepository,
        IGenericRepository<StudentProfile> studentRepository,
        IGenericRepository<TutorProfile> tutorRepository,
        IGenericRepository<Subject> subjectRepository,
        IGenericRepository<EducationLevel> educationLevelRepository,
        TpeduContext context)
    {
        _classRequestRepository = classRequestRepository;
        _studentRepository = studentRepository;
        _tutorRepository = tutorRepository;
        _subjectRepository = subjectRepository;
        _educationLevelRepository = educationLevelRepository;
        _context = context;
    }

    public async Task<ClassRequestResponseDto?> CreateClassRequestAsync(CreateClassRequestDto dto)
    {
        try
        {
            // Validate Foreign Keys
            var student = await _studentRepository.GetByIdAsync(dto.StudentId);
            if (student == null || student.DeletedAt != null)
            {
                Console.WriteLine($"Student with ID {dto.StudentId} not found");
                return null;
            }

            var tutor = await _tutorRepository.GetByIdAsync(dto.TutorId);
            if (tutor == null || tutor.DeletedAt != null)
            {
                Console.WriteLine($"Tutor with ID {dto.TutorId} not found");
                return null;
            }

            var subject = await _subjectRepository.GetByIdAsync(dto.SubjectId);
            if (subject == null)
            {
                Console.WriteLine($"Subject with ID {dto.SubjectId} not found");
                return null;
            }

            var educationLevel = await _educationLevelRepository.GetByIdAsync(dto.EducationLevelId);
            if (educationLevel == null)
            {
                Console.WriteLine($"EducationLevel with ID {dto.EducationLevelId} not found");
                return null;
            }

            var classRequest = new ClassRequest
            {
                Id = Guid.NewGuid().ToString(),
                StudentId = dto.StudentId,
                TutorId = dto.TutorId,
                SubjectId = dto.SubjectId,
                EducationLevelId = dto.EducationLevelId,
                Schedule = dto.Schedule,
                Budget = dto.Budget,
                Status = dto.Status ?? "Pending",
                Mode = dto.Mode
            };

            await _classRequestRepository.CreateAsync(classRequest);

            // Lấy dữ liệu đầy đủ từ database
            var result = await _classRequestRepository.GetAsync(cr => cr.Id == classRequest.Id);
            if (result == null) return null;

            return MapToResponseDto(result);
        }
        catch (Exception ex)
        {
            // Log lỗi để debug
            Console.WriteLine($"Error creating class request: {ex.Message}");
            return null;
        }
    }

    public async Task<ClassRequestResponseDto?> GetClassRequestByIdAsync(string id)
    {
        try
        {
            var classRequest = await _classRequestRepository.GetAsync(
                cr => cr.Id == id && cr.DeletedAt == null,
                includes: query => query
                    .Include(cr => cr.Student)
                        .ThenInclude(s => s.User)
                    .Include(cr => cr.Tutor)
                        .ThenInclude(t => t.User)
                    .Include(cr => cr.Subject)
                    .Include(cr => cr.EducationLevel)
            );

            if (classRequest == null) return null;

            return MapToResponseDto(classRequest);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<IEnumerable<ClassRequestResponseDto>> GetAllClassRequestsAsync()
    {
        try
        {
            var classRequests = await _classRequestRepository.GetAllAsync(
                filter: cr => cr.DeletedAt == null,
                includes: query => query
                    .Include(cr => cr.Student)
                        .ThenInclude(s => s.User)
                    .Include(cr => cr.Tutor)
                        .ThenInclude(t => t.User)
                    .Include(cr => cr.Subject)
                    .Include(cr => cr.EducationLevel)
            );

            return classRequests.Select(MapToResponseDto);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting all class requests: {ex.Message}");
            return new List<ClassRequestResponseDto>();
        }
    }

    public async Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByStudentIdAsync(string studentId)
    {
        try
        {
            var classRequests = await _classRequestRepository.GetAllAsync(
                filter: cr => cr.StudentId == studentId && cr.DeletedAt == null,
                includes: query => query
                    .Include(cr => cr.Student)
                        .ThenInclude(s => s.User)
                    .Include(cr => cr.Tutor)
                        .ThenInclude(t => t.User)
                    .Include(cr => cr.Subject)
                    .Include(cr => cr.EducationLevel)
            );

            return classRequests.Select(MapToResponseDto);
        }
        catch (Exception)
        {
            return new List<ClassRequestResponseDto>();
        }
    }

    public async Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByTutorIdAsync(string tutorId)
    {
        try
        {
            var classRequests = await _classRequestRepository.GetAllAsync(
                filter: cr => cr.TutorId == tutorId && cr.DeletedAt == null,
                includes: query => query
                    .Include(cr => cr.Student)
                        .ThenInclude(s => s.User)
                    .Include(cr => cr.Tutor)
                        .ThenInclude(t => t.User)
                    .Include(cr => cr.Subject)
                    .Include(cr => cr.EducationLevel)
            );

            return classRequests.Select(MapToResponseDto);
        }
        catch (Exception)
        {
            return new List<ClassRequestResponseDto>();
        }
    }

    public async Task<ClassRequestResponseDto?> UpdateClassRequestAsync(UpdateClassRequestDto dto)
    {
        try
        {
            var classRequest = await _classRequestRepository.GetByIdAsync(dto.Id);
            if (classRequest == null || classRequest.DeletedAt != null) return null;

            // Update only provided fields
            if (!string.IsNullOrEmpty(dto.StudentId))
                classRequest.StudentId = dto.StudentId;
            if (!string.IsNullOrEmpty(dto.TutorId))
                classRequest.TutorId = dto.TutorId;
            if (!string.IsNullOrEmpty(dto.SubjectId))
                classRequest.SubjectId = dto.SubjectId;
            if (!string.IsNullOrEmpty(dto.EducationLevelId))
                classRequest.EducationLevelId = dto.EducationLevelId;
            if (!string.IsNullOrEmpty(dto.Schedule))
                classRequest.Schedule = dto.Schedule;
            if (dto.Budget.HasValue)
                classRequest.Budget = dto.Budget.Value;
            if (!string.IsNullOrEmpty(dto.Status))
                classRequest.Status = dto.Status;
            if (!string.IsNullOrEmpty(dto.Mode))
                classRequest.Mode = dto.Mode;

            classRequest.UpdatedAt = DateTime.Now;

            await _classRequestRepository.UpdateAsync(classRequest);

            return await GetClassRequestByIdAsync(classRequest.Id);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<bool> DeleteClassRequestAsync(string id)
    {
        try
        {
            var classRequest = await _classRequestRepository.GetByIdAsync(id);
            if (classRequest == null || classRequest.DeletedAt != null) return false;

            classRequest.DeletedAt = DateTime.Now;
            classRequest.UpdatedAt = DateTime.Now;

            await _classRequestRepository.UpdateAsync(classRequest);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> UpdateClassRequestStatusAsync(string id, string status)
    {
        try
        {
            var classRequest = await _classRequestRepository.GetByIdAsync(id);
            if (classRequest == null || classRequest.DeletedAt != null) return false;

            classRequest.Status = status;
            classRequest.UpdatedAt = DateTime.Now;

            await _classRequestRepository.UpdateAsync(classRequest);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> CancelClassRequestAsync(string id)
    {
        try
        {
            // Validate ID format
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out _))
            {
                Console.WriteLine($"Invalid ID format: {id}");
                return false;
            }

            var classRequest = await _classRequestRepository.GetByIdAsync(id);
            if (classRequest == null || classRequest.DeletedAt != null) 
            {
                Console.WriteLine($"ClassRequest with ID {id} not found or deleted");
                return false;
            }

            // Chỉ cho phép hủy nếu status là Pending hoặc Approved
            if (classRequest.Status != "Pending" && classRequest.Status != "Approved")
            {
                Console.WriteLine($"Cannot cancel ClassRequest with status: {classRequest.Status}");
                return false;
            }

            classRequest.Status = "Cancelled";
            classRequest.UpdatedAt = DateTime.Now;

            await _classRequestRepository.UpdateAsync(classRequest);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static ClassRequestResponseDto MapToResponseDto(ClassRequest classRequest)
    {
        return new ClassRequestResponseDto
        {
            Id = classRequest.Id,
            Schedule = classRequest.Schedule ?? string.Empty,
            Budget = classRequest.Budget ?? 0,
            Status = classRequest.Status ?? string.Empty,
            Mode = classRequest.Mode ?? string.Empty,
            CreatedAt = classRequest.CreatedAt,
            UpdatedAt = classRequest.UpdatedAt,
            StudentName = classRequest.Student?.User?.UserName ?? "N/A",
            TutorName = classRequest.Tutor?.User?.UserName ?? "N/A",
            SubjectName = classRequest.Subject?.SubjectName ?? "N/A",
            EducationLevelName = classRequest.EducationLevel?.LevelName ?? "N/A"
        };
    }
}