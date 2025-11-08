using BusinessLayer.DTOs.Schedule.Class;
using BusinessLayer.DTOs.Schedule.ClassSchedule;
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
    public class ClassScheduleService : IClassScheduleService
    {
        private readonly TpeduContext _context;
        private readonly IScheduleUnitOfWork _uow;
        private readonly ITutorProfileService _tutorProfileService;
        public ClassScheduleService(
            IScheduleUnitOfWork uow,
            TpeduContext context,
            ITutorProfileService tutorProfileService)
        {
            _uow = uow;
            _context = context;
            _tutorProfileService = tutorProfileService;
        }

        #region POST
        public async Task<ClassDto> CreateRecurringClassScheduleAsync(string tutorId, CreateClassScheduleDto createDto)
        {
            // Validation
            foreach (var rule in createDto.ScheduleRules)
            {
                if (rule.EndTime <= rule.StartTime)
                {
                    throw new InvalidOperationException($"Lịch học {rule.DayOfWeek} có giờ kết thúc sớm hơn giờ bắt đầu.");
                }
            }

            // Transaction start

            // Create Class
            var newClass = new Class();
            var executionStrategy = _context.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    newClass = new Class
                    {
                        Id = Guid.NewGuid().ToString(),
                        TutorId = tutorId,
                        Title = createDto.Title,
                        Description = createDto.Description,
                        Price = createDto.Price,
                        Subject = createDto.Subject,
                        EducationLevel = createDto.EducationLevel,
                        Location = createDto.Location,
                        Mode = createDto.Mode, // Enum
                        StudentLimit = createDto.StudentLimit,
                        ClassStartDate = createDto.ClassStartDate,
                        OnlineStudyLink = createDto.OnlineStudyLink,
                        Status = ClassStatus.Pending, // wait student enroll
                        CurrentStudentCount = 0
                    };

                    await _uow.Classes.CreateAsync(newClass);

                    // 3. Tạo ClassSchedule (Rules)
                    var newSchedules = createDto.ScheduleRules.Select(ruleDto => new ClassSchedule
                    {
                        Id = Guid.NewGuid().ToString(),
                        ClassId = newClass.Id,
                        DayOfWeek = (byte)ruleDto.DayOfWeek, // Enum -> byte
                        StartTime = ruleDto.StartTime,       // TimeSpan
                        EndTime = ruleDto.EndTime          // TimeSpan
                    }).ToList();

                    // Dùng context để AddRange (vì ClassSchedule không có repo riêng trong UoW)
                    await _context.ClassSchedules.AddRangeAsync(newSchedules);

                    // 4. Save 1 lần duy nhất
                    await _uow.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });

            // Transaction end
            return MapToClassDto(newClass, createDto.ScheduleRules);
        }

        #endregion

        #region GET
        /// <summary>
        /// [Public] Lấy chi tiết 1 lớp học (do Gia sư tạo)
        /// </summary>
        public async Task<ClassDto?> GetClassByIdAsync(string classId)
        {
            var targetClass = await _uow.Classes.GetAsync(
                filter: c => c.Id == classId,
                includes: q => q.Include(c => c.ClassSchedules)
                                .Include(c => c.Tutor).ThenInclude(t => t.User)
            );

            if (targetClass == null)
                throw new KeyNotFoundException($"Không tìm thấy lớp học với ID '{classId}'.");

            return MapToClassDto(targetClass, null); // Không cần truyền rules
        }

        /// <summary>
        /// [Public] Lấy các lớp đang chờ/đang hoạt động
        /// </summary>
        public async Task<IEnumerable<ClassDto>> GetAvailableClassesAsync()
        {
            var classes = await _uow.Classes.GetAllAsync(
                filter: c => (c.Status == ClassStatus.Pending || c.Status == ClassStatus.Active)
                             && c.DeletedAt == null,
                includes: q => q.Include(c => c.ClassSchedules)
                                .Include(c => c.Tutor).ThenInclude(t => t.User)
            );
            return classes.Select(cls => MapToClassDto(cls, null));
        }

        /// <summary>
        /// [Tutor] Lấy các lớp của tôi (Gia sư)
        /// </summary>
        public async Task<IEnumerable<ClassDto>> GetMyClassesAsync(string tutorUserId)
        {
            var tutorProfileId = await _tutorProfileService.GetTutorProfileIdByUserIdAsync(tutorUserId);
            if (tutorProfileId == null)
                throw new UnauthorizedAccessException("Tài khoản gia sư không hợp lệ.");

            var classes = await _uow.Classes.GetAllAsync(
                filter: c => c.TutorId == tutorProfileId && c.DeletedAt == null,
                includes: q => q.Include(c => c.ClassSchedules)
                                .Include(c => c.Tutor).ThenInclude(t => t.User)
            );
            return classes.Select(cls => MapToClassDto(cls, null));
        }
        #endregion

        #region PUT (Mới - Yêu cầu của bạn)

        /// <summary>
        /// [Tutor] Cập nhật thông tin cơ bản của lớp học
        /// </summary>
        public async Task<ClassDto?> UpdateClassAsync(string tutorUserId, string classId, UpdateClassDto dto)
        {
            var tutorProfileId = await _tutorProfileService.GetTutorProfileIdByUserIdAsync(tutorUserId);
            if (tutorProfileId == null)
                throw new UnauthorizedAccessException("Tài khoản gia sư không hợp lệ.");

            var targetClass = await _uow.Classes.GetAsync(
                filter: c => c.Id == classId && c.TutorId == tutorProfileId,
                includes: q => q.Include(c => c.ClassSchedules)
            );

            if (targetClass == null)
                throw new KeyNotFoundException("Không tìm thấy lớp học hoặc bạn không có quyền sửa.");

            // QUAN TRỌNG: Chỉ cho phép sửa khi lớp CHƯA CÓ AI HỌC (Pending)
            if (targetClass.Status != ClassStatus.Pending)
                throw new InvalidOperationException($"Không thể sửa lớp học đang ở trạng thái '{targetClass.Status}'.");

            // Cập nhật
            targetClass.Title = dto.Title;
            targetClass.Description = dto.Description;
            targetClass.Price = dto.Price;
            targetClass.Location = dto.Location;
            targetClass.StudentLimit = dto.StudentLimit;
            targetClass.OnlineStudyLink = dto.OnlineStudyLink;

            await _uow.Classes.UpdateAsync(targetClass); // Không save
            await _uow.SaveChangesAsync(); // Save

            return MapToClassDto(targetClass, null);
        }

        /// <summary>
        /// [Tutor] Cập nhật lịch học (rules) của lớp học
        /// </summary>
        public async Task<bool> UpdateClassScheduleAsync(string tutorUserId, string classId, UpdateClassScheduleDto dto)
        {
            var tutorProfileId = await _tutorProfileService.GetTutorProfileIdByUserIdAsync(tutorUserId);
            if (tutorProfileId == null)
                throw new UnauthorizedAccessException("Tài khoản gia sư không hợp lệ.");

            // Transaction: Xóa cũ, thêm mới
            var executionStrategy = _context.Database.CreateExecutionStrategy();
            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var targetClass = await _uow.Classes.GetAsync(
                        filter: c => c.Id == classId && c.TutorId == tutorProfileId);

                    if (targetClass == null)
                        throw new KeyNotFoundException("Không tìm thấy lớp học hoặc bạn không có quyền sửa.");

                    // QUAN TRỌNG: Chỉ cho phép sửa khi lớp CHƯA CÓ AI HỌC (Pending)
                    if (targetClass.Status != ClassStatus.Pending)
                        throw new InvalidOperationException($"Không thể sửa lịch của lớp học đang ở trạng thái '{targetClass.Status}'.");

                    // 1. Xóa schedules cũ
                    var oldSchedules = await _context.ClassSchedules
                        .Where(crs => crs.ClassId == classId)
                        .ToListAsync();
                    _context.ClassSchedules.RemoveRange(oldSchedules);

                    // 2. Thêm schedules mới
                    var newSchedules = dto.ScheduleRules.Select(s => new ClassSchedule
                    {
                        Id = Guid.NewGuid().ToString(),
                        ClassId = classId,
                        DayOfWeek = (byte)s.DayOfWeek,
                        StartTime = s.StartTime,
                        EndTime = s.EndTime
                    }).ToList();
                    await _context.ClassSchedules.AddRangeAsync(newSchedules);

                    // 3. Save
                    await _uow.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
            return true;
        }
        #endregion

        #region DELETE (Mới)
        /// <summary>
        /// [Tutor] Xóa một lớp học
        /// </summary>
        public async Task<bool> DeleteClassAsync(string tutorUserId, string classId)
        {
            var tutorProfileId = await _tutorProfileService.GetTutorProfileIdByUserIdAsync(tutorUserId);
            if (tutorProfileId == null)
                throw new UnauthorizedAccessException("Tài khoản gia sư không hợp lệ.");

            // Transaction (Xóa Class và ClassSchedule)
            var executionStrategy = _context.Database.CreateExecutionStrategy();
            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var targetClass = await _uow.Classes.GetAsync(
                        filter: c => c.Id == classId && c.TutorId == tutorProfileId
                    );

                    if (targetClass == null)
                        throw new KeyNotFoundException("Không tìm thấy lớp học hoặc bạn không có quyền xóa.");

                    // QUAN TRỌNG: Chỉ cho phép xóa khi lớp CHƯA CÓ AI HỌC (Pending)
                    if (targetClass.Status != ClassStatus.Pending)
                        throw new InvalidOperationException($"Không thể xóa lớp học đang ở trạng thái '{targetClass.Status}'.");

                    // 1. Xóa các ClassSchedule (rules)
                    var schedules = await _context.ClassSchedules.Where(cs => cs.ClassId == classId).ToListAsync();
                    _context.ClassSchedules.RemoveRange(schedules);

                    // 2. Xóa Class
                    _context.Classes.Remove(targetClass); // Dùng context để xóa

                    // 3. Save
                    await _uow.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
            return true;
        }

        #endregion

        #region Helper
        private ClassDto MapToClassDto(Class cls, List<RecurringScheduleRuleDto> rules = null)
        {
            var scheduleRules = rules ?? cls.ClassSchedules.Select(r => new RecurringScheduleRuleDto
            {
                DayOfWeek = (DayOfWeek)r.DayOfWeek,
                StartTime = r.StartTime,
                EndTime = r.EndTime
            }).ToList();

            // DTO ClassDto.cs dùng string Mode
            return new ClassDto
            {
                Id = cls.Id,
                TutorId = cls.TutorId,
                Title = cls.Title,
                Description = cls.Description,
                Subject = cls.Subject,
                EducationLevel = cls.EducationLevel,
                Price = cls.Price ?? 0,
                Status = cls.Status ?? ClassStatus.Pending,
                CreatedAt = cls.CreatedAt,
                UpdatedAt = cls.UpdatedAt,
                Location = cls.Location,
                CurrentStudentCount = cls.CurrentStudentCount,
                StudentLimit = cls.StudentLimit,
                Mode = cls.Mode.ToString(), // Enum -> String
                ClassStartDate = cls.ClassStartDate,
                OnlineStudyLink = cls.OnlineStudyLink,
                ScheduleRules = rules // Trả về các rule đã dùng để tạo
            };
        }

        #endregion
        }
    }