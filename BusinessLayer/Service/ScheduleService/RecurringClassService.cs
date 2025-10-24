using BusinessLayer.DTOs.Schedule.RecurringSchedule;
using BusinessLayer.Service.Interface;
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
    public class RecurringClassService : IRecurringClassService
    {
        private readonly TpeduContext _context;
        // (Bạn có thể inject IGenericRepository<Subject> nếu cần check SubjectId tồn tại)
        private readonly IGenericRepository<Subject> _subjectRepository;
        private readonly IGenericRepository<EducationLevel> _educationLevelService;
        private readonly ITutorProfileService _tutorProfileService;

        public RecurringClassService(TpeduContext context, IGenericRepository<Subject> subjectRepository, IGenericRepository<EducationLevel> educationLevelService)
        {
            _context = context;
            _subjectRepository = subjectRepository;
            _educationLevelService = educationLevelService;
        }

        public async Task<ClassDto> CreateRecurringClassAsync(string tutorId, CreateRecurringClassDto createDto)
        {
            // Validation
            foreach (var rule in createDto.ScheduleRules)
            {
                if (rule.EndTime <= rule.StartTime)
                {
                    throw new ArgumentException($"Lịch học {rule.DayOfWeek} có giờ kết thúc sớm hơn giờ bắt đầu.");
                }
            }
            // Check SubjectId, level
            var subject = await _subjectRepository.GetAsync(s => s.Id == createDto.SubjectId);
            if (subject == null)
            {
                Console.WriteLine("SubjectId not found: " + createDto.SubjectId);
                throw new ArgumentException("Môn học (Subject) không tồn tại.");
            }

            var level = await _educationLevelService.GetAsync(s => s.Id == createDto.EducationLevelId);
            if (level == null)
            {
                Console.WriteLine("EducationLevelId not found: " + createDto.EducationLevelId);
                throw new ArgumentException("Cáp học (EducationLevel) này không tồn tại.");
            }

            // Transaction start

            // Create Class
            var newClass = new Class
            {
                Id = Guid.NewGuid().ToString(),
                TutorId = tutorId,
                Title = createDto.Title,
                Description = createDto.Description,
                SubjectId = createDto.SubjectId,
                TotalSessions = createDto.TotalSessions,
                Status = "PENDING", // Status wait for student

                EducationLevelId = createDto.EducationLevelId,
                Price = createDto.Price,

                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Classes.AddAsync(newClass);

            // Create RecurringSchedule
            foreach (var ruleDto in createDto.ScheduleRules)
            {
                var newScheduleRule = new RecurringSchedule
                {
                    Id = Guid.NewGuid().ToString(),
                    ClassId = newClass.Id,

                    // enum DayOfWeek (0-6) to byte
                    DayOfWeek = (byte)ruleDto.DayOfWeek,

                    // Entity, DTO are TimeOnly
                    StartTime = ruleDto.StartTime,
                    EndTime = ruleDto.EndTime,

                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _context.RecurringSchedules.AddAsync(newScheduleRule);
            }

            // Save all
            await _context.SaveChangesAsync();

            // Return to DTO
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
                ScheduleRules = createDto.ScheduleRules // Return the same rules
            };
        }
    }
}