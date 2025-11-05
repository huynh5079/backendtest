//using BusinessLayer.DTOs.ClassRequest;
//using BusinessLayer.Service.Interface;
//using DataLayer.Entities;
//using DataLayer.Repositories.GenericType.Abstraction;
//using DataLayer.Repositories.GenericType;
//using System;
//using Microsoft.EntityFrameworkCore;
//using System.Linq.Expressions;

//namespace BusinessLayer.Service.ScheduleService;

//public class ClassRequestService : IClassRequestService
//{
//    private readonly IGenericRepository<ClassRequest> _classRequestRepository;
//    private readonly IGenericRepository<StudentProfile> _studentRepository;
//    private readonly IGenericRepository<TutorProfile> _tutorRepository;
//    //private readonly IGenericRepository<Subject> _subjectRepository;
//    //private readonly IGenericRepository<EducationLevel> _educationLevelRepository;
//    private readonly TpeduContext _context;

//    public ClassRequestService(
//        IGenericRepository<ClassRequest> classRequestRepository,
//        IGenericRepository<StudentProfile> studentRepository,
//        IGenericRepository<TutorProfile> tutorRepository,
//        //IGenericRepository<Subject> subjectRepository,
//        //IGenericRepository<EducationLevel> educationLevelRepository,
//        TpeduContext context)
//    {
//        _classRequestRepository = classRequestRepository;
//        _studentRepository = studentRepository;
//        _tutorRepository = tutorRepository;
//        //_subjectRepository = subjectRepository;
//        //_educationLevelRepository = educationLevelRepository;
//        _context = context;
//    }

//    // Trạng thái hợp lệ và luật chuyển trạng thái
//    private static readonly HashSet<string> ValidStatuses = new(new[] { "Pending", "Active", "Cancelled", "Expired", "Matched", "Completed" }, StringComparer.OrdinalIgnoreCase);

//    private static readonly Dictionary<string, HashSet<string>> AllowedTransitions = new(StringComparer.OrdinalIgnoreCase)
//    {
//        { "Pending", new HashSet<string>(new[]{ "Active", "Cancelled" }, StringComparer.OrdinalIgnoreCase) },
//        { "Active", new HashSet<string>(new[]{ "Expired", "Matched", "Completed" }, StringComparer.OrdinalIgnoreCase) },
//        { "Cancelled", new HashSet<string>(Array.Empty<string>(), StringComparer.OrdinalIgnoreCase) },
//        { "Expired", new HashSet<string>(Array.Empty<string>(), StringComparer.OrdinalIgnoreCase) },
//        { "Matched", new HashSet<string>(Array.Empty<string>(), StringComparer.OrdinalIgnoreCase) },
//        { "Completed", new HashSet<string>(Array.Empty<string>(), StringComparer.OrdinalIgnoreCase) }
//    };

//    private static bool IsValidStatus(string status) => !string.IsNullOrWhiteSpace(status) && ValidStatuses.Contains(status);

//    private static bool IsAllowedTransition(string fromStatus, string toStatus)
//    {
//        if (string.Equals(fromStatus, toStatus, StringComparison.OrdinalIgnoreCase)) return true; // cho phép giữ nguyên
//        return AllowedTransitions.TryGetValue(fromStatus, out var nexts) && nexts.Contains(toStatus);
//    }

//    public async Task<ClassRequestResponseDto?> CreateClassRequestAsync(CreateClassRequestDto dto)
//    {
//        try
//        {
//            // Validate Foreign Keys
//            var student = await _studentRepository.GetByIdAsync(dto.StudentId);
//            if (student == null || student.DeletedAt != null)
//            {
//                Console.WriteLine($"Student with ID {dto.StudentId} not found");
//                return null;
//            }

//            var tutor = await _tutorRepository.GetByIdAsync(dto.TutorId);
//            if (tutor == null || tutor.DeletedAt != null)
//            {
//                Console.WriteLine($"Tutor with ID {dto.TutorId} not found");
//                return null;
//            }

//            //var subject = await _subjectRepository.GetByIdAsync(dto.SubjectId);
//            //if (subject == null)
//            //{
//            //    Console.WriteLine($"Subject with ID {dto.SubjectId} not found");
//            //    return null;
//            //}

//            //var educationLevel = await _educationLevelRepository.GetByIdAsync(dto.EducationLevelId);
//            //if (educationLevel == null)
//            //{
//            //    Console.WriteLine($"EducationLevel with ID {dto.EducationLevelId} not found");
//            //    return null;
//            //}

//            var classRequest = new ClassRequest
//            {
//                Id = Guid.NewGuid().ToString(),
//                StudentId = dto.StudentId,
//                TutorId = dto.TutorId,
//                //SubjectId = dto.SubjectId,
//                //EducationLevelId = dto.EducationLevelId,
//                Description = dto.Description,
//                Location = dto.Location,
//                //SessionCount = dto.SessionCount,
//                SpecialRequirements = dto.SpecialRequirements,
//                Budget = dto.Budget,
//                Status = dto.Status ?? "Pending", // Cho phép sửa/hủy trước khi admin duyệt
//                Mode = dto.Mode,
//                ExpiryDate = DateTime.Now.AddDays(5) // Tự động hết hạn sau 5 ngày
//            };

//            await _classRequestRepository.CreateAsync(classRequest);

//            // Lấy dữ liệu đầy đủ từ database
//            var result = await _classRequestRepository.GetAsync(cr => cr.Id == classRequest.Id);
//            if (result == null) return null;

//            return MapToResponseDto(result);
//        }
//        catch (Exception ex)
//        {
//            // Log lỗi để debug
//            Console.WriteLine($"Error creating class request: {ex.Message}");
//            return null;
//        }
//    }

//    public async Task<ClassRequestResponseDto?> GetClassRequestByIdAsync(string id)
//    {
//        try
//        {
//            var classRequest = await _classRequestRepository.GetAsync(
//                cr => cr.Id == id && cr.DeletedAt == null,
//                includes: query => query
//                    .Include(cr => cr.Student)
//                        .ThenInclude(s => s.User)
//                    .Include(cr => cr.Tutor)
//                        .ThenInclude(t => t.User)
//                    .Include(cr => cr.Subject)
//                    .Include(cr => cr.EducationLevel)
//            );

//            if (classRequest == null) return null;

//            return MapToResponseDto(classRequest);
//        }
//        catch (Exception)
//        {
//            return null;
//        }
//    }

//    public async Task<IEnumerable<ClassRequestResponseDto>> GetAllClassRequestsAsync()
//    {
//        try
//        {
//            // Chỉ hiển thị request đã được admin duyệt (Active) và chưa hết hạn
//            var classRequests = await _classRequestRepository.GetAllAsync(
//                filter: cr => cr.DeletedAt == null && cr.Status == "Active" && (cr.ExpiryDate == null || cr.ExpiryDate > DateTime.Now),
//                includes: query => query
//                    .Include(cr => cr.Student)
//                        .ThenInclude(s => s.User)
//                    .Include(cr => cr.Tutor)
//                        .ThenInclude(t => t.User)
//                    .Include(cr => cr.Subject)
//                    .Include(cr => cr.EducationLevel)
//            );

//            return classRequests.Select(MapToResponseDto);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error getting all class requests: {ex.Message}");
//            return new List<ClassRequestResponseDto>();
//        }
//    }

//    public async Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByStudentIdAsync(string studentId)
//    {
//        try
//        {
//            var classRequests = await _classRequestRepository.GetAllAsync(
//                filter: cr => cr.StudentId == studentId && cr.DeletedAt == null,
//                includes: query => query
//                    .Include(cr => cr.Student)
//                        .ThenInclude(s => s.User)
//                    .Include(cr => cr.Tutor)
//                        .ThenInclude(t => t.User)
//                    .Include(cr => cr.Subject)
//                    .Include(cr => cr.EducationLevel)
//            );

//            return classRequests.Select(MapToResponseDto);
//        }
//        catch (Exception)
//        {
//            return new List<ClassRequestResponseDto>();
//        }
//    }

//    public async Task<IEnumerable<ClassRequestResponseDto>> GetClassRequestsByTutorIdAsync(string tutorId)
//    {
//        try
//        {
//            var classRequests = await _classRequestRepository.GetAllAsync(
//                filter: cr => cr.TutorId == tutorId && cr.DeletedAt == null,
//                includes: query => query
//                    .Include(cr => cr.Student)
//                        .ThenInclude(s => s.User)
//                    .Include(cr => cr.Tutor)
//                        .ThenInclude(t => t.User)
//                    .Include(cr => cr.Subject)
//                    .Include(cr => cr.EducationLevel)
//            );

//            return classRequests.Select(MapToResponseDto);
//        }
//        catch (Exception)
//        {
//            return new List<ClassRequestResponseDto>();
//        }
//    }

//    public async Task<(IEnumerable<ClassRequestResponseDto> Data, int TotalCount)> GetClassRequestsWithPaginationAsync(
//        int page,
//        int pageSize,
//        string? status = null,
//        string? studentId = null,
//        string? tutorId = null,
//        string? subjectId = null,
//        string? educationLevelId = null,
//        string? mode = null,
//        string? scheduleContains = null,
//        string? locationContains = null)
//    {
//        try
//        {
//            // Xây dựng IQueryable EF (không dùng Compile) để SQL hóa toàn bộ filter
//            IQueryable<ClassRequest> query = _context.ClassRequests
//                .Where(cr => cr.DeletedAt == null);

//            if (!string.IsNullOrEmpty(status))
//                query = query.Where(cr => cr.Status == status);

//            if (!string.IsNullOrEmpty(studentId))
//                query = query.Where(cr => cr.StudentId == studentId);

//            if (!string.IsNullOrEmpty(tutorId))
//                query = query.Where(cr => cr.TutorId == tutorId);

//            //if (!string.IsNullOrEmpty(subjectId))
//            //    query = query.Where(cr => cr.SubjectId == subjectId);

//            //if (!string.IsNullOrEmpty(educationLevelId))
//            //    query = query.Where(cr => cr.EducationLevelId == educationLevelId);

//            if (!string.IsNullOrEmpty(mode))
//                query = query.Where(cr => cr.Mode == mode);

//            /*if (!string.IsNullOrEmpty(scheduleContains))
//                query = query.Where(cr => cr.Schedule != null && EF.Functions.Like(cr.Schedule, "%" + scheduleContains + "%"));*/

//            if (!string.IsNullOrEmpty(locationContains))
//                query = query.Where(cr => cr.Student != null && cr.Student.User != null && cr.Student.User.Address != null &&
//                                           EF.Functions.Like(cr.Student.User.Address, "%" + locationContains + "%"));

//            // Include và sắp xếp
//            query = query
//                .Include(cr => cr.Student)!.ThenInclude(s => s.User)
//                .Include(cr => cr.Tutor)!.ThenInclude(t => t.User)
//                .Include(cr => cr.Subject)
//                .Include(cr => cr.EducationLevel)
//                .OrderByDescending(cr => cr.CreatedAt);

//            // Phân trang tại database
//            var totalCount = await query.CountAsync();
//            var pageData = await query
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToListAsync();

//            var data = pageData.Select(MapToResponseDto);

//            return (data, totalCount);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error getting class requests with pagination: {ex.Message}");
//            return (new List<ClassRequestResponseDto>(), 0);
//        }
//    }

//    public async Task<ClassRequestResponseDto?> UpdateClassRequestAsync(UpdateClassRequestDto dto)
//    {
//        try
//        {
//            var classRequest = await _classRequestRepository.GetByIdAsync(dto.Id);
//            if (classRequest == null || classRequest.DeletedAt != null) return null;

//            // Chỉ cho phép edit khi status là Pending
//            if (classRequest.Status != "Pending")
//            {
//                Console.WriteLine($"Cannot edit ClassRequest with status: {classRequest.Status}. Only Pending requests can be edited.");
//                return null;
//            }

//            // Update only provided fields
//            if (!string.IsNullOrEmpty(dto.StudentId))
//                classRequest.StudentId = dto.StudentId;
//            if (!string.IsNullOrEmpty(dto.TutorId))
//                classRequest.TutorId = dto.TutorId;
//            //if (!string.IsNullOrEmpty(dto.SubjectId))
//            //    classRequest.SubjectId = dto.SubjectId;
//            //if (!string.IsNullOrEmpty(dto.EducationLevelId))
//            //    classRequest.EducationLevelId = dto.EducationLevelId;
//            if (!string.IsNullOrEmpty(dto.Description))
//                classRequest.Description = dto.Description;
//            if (!string.IsNullOrEmpty(dto.Location))
//                classRequest.Location = dto.Location;
//            //if (dto.SessionCount.HasValue)
//            //    classRequest.SessionCount = dto.SessionCount.Value;
//            if (!string.IsNullOrEmpty(dto.SpecialRequirements))
//                classRequest.SpecialRequirements = dto.SpecialRequirements;
//            if (dto.Budget.HasValue)
//                classRequest.Budget = dto.Budget.Value;
//            if (!string.IsNullOrEmpty(dto.Status))
//                classRequest.Status = dto.Status;
//            if (!string.IsNullOrEmpty(dto.Mode))
//                classRequest.Mode = dto.Mode;

//            classRequest.UpdatedAt = DateTime.Now;

//            await _classRequestRepository.UpdateAsync(classRequest);

//            return await GetClassRequestByIdAsync(classRequest.Id);
//        }
//        catch (Exception)
//        {
//            return null;
//        }
//    }

//    public async Task<bool> DeleteClassRequestAsync(string id)
//    {
//        try
//        {
//            var classRequest = await _classRequestRepository.GetByIdAsync(id);
//            if (classRequest == null || classRequest.DeletedAt != null) return false;

//            classRequest.DeletedAt = DateTime.Now;
//            classRequest.UpdatedAt = DateTime.Now;

//            await _classRequestRepository.UpdateAsync(classRequest);

//            return true;
//        }
//        catch (Exception)
//        {
//            return false;
//        }
//    }

//    public async Task<bool> UpdateClassRequestStatusAsync(string id, string status)
//    {
//        try
//        {
//            var classRequest = await _classRequestRepository.GetByIdAsync(id);
//            if (classRequest == null || classRequest.DeletedAt != null) return false;

//            // Validate giá trị status hợp lệ
//            if (!IsValidStatus(status))
//            {
//                Console.WriteLine($"Invalid status value: {status}");
//                return false;
//            }

//            // Validate chuyển trạng thái hợp lệ theo luồng
//            var currentStatus = classRequest.Status ?? string.Empty;
//            if (!IsAllowedTransition(currentStatus, status))
//            {
//                Console.WriteLine($"Invalid status transition: {currentStatus} -> {status}");
//                return false;
//            }

//            classRequest.Status = status;
//            classRequest.UpdatedAt = DateTime.Now;

//            await _classRequestRepository.UpdateAsync(classRequest);

//            return true;
//        }
//        catch (Exception)
//        {
//            return false;
//        }
//    }

//    public async Task<bool> CancelClassRequestAsync(string id)
//    {
//        try
//        {
//            // Validate ID format
//            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out _))
//            {
//                Console.WriteLine($"Invalid ID format: {id}");
//                return false;
//            }

//            var classRequest = await _classRequestRepository.GetByIdAsync(id);
//            if (classRequest == null || classRequest.DeletedAt != null) 
//            {
//                Console.WriteLine($"ClassRequest with ID {id} not found or deleted");
//                return false;
//            }

//            // Chỉ cho phép hủy nếu status là Pending (chưa hiển thị cho Tutor)
//            if (classRequest.Status != "Pending")
//            {
//                Console.WriteLine($"Cannot cancel ClassRequest with status: {classRequest.Status}");
//                return false;
//            }

//            classRequest.Status = "Cancelled";
//            classRequest.UpdatedAt = DateTime.Now;

//            await _classRequestRepository.UpdateAsync(classRequest);

//            return true;
//        }
//        catch (Exception)
//        {
//            return false;
//        }
//    }

//    public async Task<(bool Success, string Message)> ValidateEditPermissionAsync(string id)
//    {
//        try
//        {
//            var classRequest = await _classRequestRepository.GetByIdAsync(id);
//            if (classRequest == null || classRequest.DeletedAt != null)
//            {
//                return (false, "Không tìm thấy class request");
//            }

//            if (classRequest.Status != "Pending")
//            {
//                return (false, $"Không thể chỉnh sửa class request với trạng thái '{classRequest.Status}'. Chỉ có thể chỉnh sửa khi trạng thái là 'Pending'.");
//            }

//            return (true, string.Empty);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error validating edit permission: {ex.Message}");
//            return (false, "Lỗi hệ thống khi kiểm tra quyền chỉnh sửa");
//        }
//    }

//    public async Task<(bool Success, string Message)> ValidateCancelPermissionAsync(string id)
//    {
//        try
//        {
//            var classRequest = await _classRequestRepository.GetByIdAsync(id);
//            if (classRequest == null || classRequest.DeletedAt != null)
//            {
//                return (false, "Không tìm thấy class request");
//            }

//            if (classRequest.Status != "Pending")
//            {
//                return (false, $"Không thể hủy class request với trạng thái '{classRequest.Status}'. Chỉ có thể hủy khi trạng thái là 'Pending' (chưa hiển thị cho Tutor).");
//            }

//            return (true, string.Empty);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error validating cancel permission: {ex.Message}");
//            return (false, "Lỗi hệ thống khi kiểm tra quyền hủy");
//        }
//    }

//    public async Task<int> ExpireClassRequestsAsync()
//    {
//        try
//        {
//            // Tìm tất cả request đã hết hạn nhưng vẫn còn Active
//            var expiredRequests = await _classRequestRepository.GetAllAsync(
//                filter: cr => cr.Status == "Active" && cr.ExpiryDate != null && cr.ExpiryDate <= DateTime.Now
//            );

//            int expiredCount = 0;
//            foreach (var request in expiredRequests)
//            {
//                request.Status = "Expired";
//                request.UpdatedAt = DateTime.Now;
//                await _classRequestRepository.UpdateAsync(request);
//                expiredCount++;
//            }

//            return expiredCount;
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error expiring class requests: {ex.Message}");
//            return 0;
//        }
//    }


//    private static ClassRequestResponseDto MapToResponseDto(ClassRequest classRequest)
//    {
//        return new ClassRequestResponseDto
//        {
//            Id = classRequest.Id,
//            Description = classRequest.Description ?? string.Empty,
//            Location = classRequest.Location ?? string.Empty,
//            //SessionCount = classRequest.SessionCount,
//            SpecialRequirements = classRequest.SpecialRequirements,
//            Budget = classRequest.Budget ?? 0,
//            Status = classRequest.Status ?? string.Empty,
//            Mode = classRequest.Mode ?? string.Empty,
//            ExpiryDate = classRequest.ExpiryDate,
//            CreatedAt = classRequest.CreatedAt,
//            UpdatedAt = classRequest.UpdatedAt,
//            StudentName = classRequest.Student?.User?.UserName ?? "N/A",
//            TutorName = classRequest.Tutor?.User?.UserName ?? "N/A",
//            //SubjectName = classRequest.Subject?.SubjectName ?? "N/A",
//            //EducationLevelName = classRequest.EducationLevel?.LevelName ?? "N/A"
//        };
//    }
//}