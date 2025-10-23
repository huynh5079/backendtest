using BusinessLayer.DTOs.Schedule.RecurringSchedule;
using BusinessLayer.Service.Interface.IScheduleService;
using DataLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.ScheduleService
{
    public class RecurringClassService : IRecurringClassService
    {
        private readonly TpeduContext _context;
        // (Bạn có thể inject IGenericRepository<Subject> nếu cần check SubjectId tồn tại)
        // private readonly IGenericRepository<Subject> _subjectRepository;

        public RecurringClassService(TpeduContext context)
        {
            _context = context;
        }

        public async Task<ClassDto> CreateRecurringClassAsync(string tutorId, CreateRecurringClassDto createDto)
        {
            // --- Validation (Nên thêm nhiều) ---
            foreach (var rule in createDto.ScheduleRules)
            {
                if (rule.EndTime <= rule.StartTime)
                {
                    throw new ArgumentException($"Lịch học {rule.DayOfWeek} có giờ kết thúc sớm hơn giờ bắt đầu.");
                }
            }
            // (Check SubjectId)

            // --- Bắt đầu Transaction (Logic chính) ---

            // 1. TẠO CLASS (Bảng Class)
            var newClass = new Class
            {
                Id = Guid.NewGuid().ToString(),
                TutorId = tutorId,
                Title = createDto.Title,
                Description = createDto.Description,
                SubjectId = createDto.SubjectId,
                TotalSessions = createDto.TotalSessions,
                Status = "PENDING", // Trạng thái "Đang chờ học sinh"

                EducationLevelId = createDto.EducationLevelId,
                Price = createDto.Price,

                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
                // Các trường khác như ClassType, Price... nếu có
            };

            await _context.Classes.AddAsync(newClass);

            //// 2. TẠO CÁC QUY TẮC LẶP (Bảng RecurringSchedule)
            //foreach (var ruleDto in createDto.ScheduleRules)
            //{
            //    var newScheduleRule = new RecurringSchedule
            //    {
            //        Id = Guid.NewGuid().ToString(),
            //        ClassId = newClass.Id,
            //        DayOfWeek = ruleDto.DayOfWeek.ToString(), // Chuyển Enum sang String
            //        StartTime = ruleDto.StartTime.ToTimeSpan(), // Chuyển TimeOnly sang TimeSpan cho EF Core
            //        EndTime = ruleDto.EndTime.ToTimeSpan(),
            //        CreatedAt = DateTime.UtcNow,
            //        UpdatedAt = DateTime.UtcNow
            //    };
            //    await _context.RecurringSchedules.AddAsync(newScheduleRule);
            //}

            // 2. TẠO CÁC QUY TẮC LẶP (Bảng RecurringSchedule)
            foreach (var ruleDto in createDto.ScheduleRules)
            {
                var newScheduleRule = new RecurringSchedule
                {
                    Id = Guid.NewGuid().ToString(),
                    ClassId = newClass.Id,

                    // --- SỬA LỖI 1 ---
                    // Chuyển trực tiếp từ enum DayOfWeek (0-6) sang byte
                    DayOfWeek = (byte)ruleDto.DayOfWeek,

                    // --- SỬA LỖI 2 ---
                    // Entity và DTO đều là TimeOnly, không cần .ToTimeSpan()
                    StartTime = ruleDto.StartTime,
                    EndTime = ruleDto.EndTime,

                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _context.RecurringSchedules.AddAsync(newScheduleRule);
            }

            // 3. LƯU TẤT CẢ THAY ĐỔI (Đảm bảo Transaction)
            await _context.SaveChangesAsync();

            // --- 4. Trả về DTO ---
            return new ClassDto
            {
                Id = newClass.Id,
                TutorId = newClass.TutorId,
                Title = newClass.Title,
                Description = newClass.Description,
                SubjectId = newClass.SubjectId,
                TotalSessions = newClass.TotalSessions,

                EducationLevelId = newClass.EducationLevelId,
                Price = newClass.Price ?? 0,

                Status = newClass.Status,
                CreatedAt = newClass.CreatedAt,
                UpdatedAt = newClass.UpdatedAt,
                ScheduleRules = createDto.ScheduleRules // Trả về các quy tắc vừa tạo
            };
        }
    }
}