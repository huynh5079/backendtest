//using BusinessLayer.DTOs.Schedule.ClassSchedule;
//using BusinessLayer.Service.Interface;
//using BusinessLayer.Service.Interface.IScheduleService;
//using DataLayer.Entities;
//using DataLayer.Repositories.GenericType.Abstraction;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BusinessLayer.Service.ScheduleService
//{
//    public class ClassScheduleService : IClassScheduleService
//    {
//        private readonly TpeduContext _context;
//        // (Bạn có thể inject IGenericRepository<Subject> nếu cần check SubjectId tồn tại)

//        //private readonly ITutorProfileService _tutorProfileService;

//        public ClassScheduleService(TpeduContext context)
//        {
//            _context = context;
//        }

//        public async Task<ClassDto> CreateRecurringClassScheduleAsync(string tutorId, CreateClassScheduleDto createDto)
//        {
//            // Validation
//            foreach (var rule in createDto.ScheduleRules)
//            {
//                if (rule.EndTime <= rule.StartTime)
//                {
//                    throw new ArgumentException($"Lịch học {rule.DayOfWeek} có giờ kết thúc sớm hơn giờ bắt đầu.");
//                }
//            }

//            // Transaction start

//            // Create Class
//            var newClass = new Class
//            {
//                Id = Guid.NewGuid().ToString(),
//                TutorId = tutorId,
//                Title = createDto.Title,
//                Description = createDto.Description,
//                Status = "PENDING", // Status wait for student

//                Price = createDto.Price,

//                CreatedAt = DateTime.UtcNow,
//                UpdatedAt = DateTime.UtcNow
//            };

//            await _context.Classes.AddAsync(newClass);

//            // Create RecurringSchedule
//            foreach (var ruleDto in createDto.ScheduleRules)
//            {
//                var newScheduleRule = new ClassSchedule
//                {
//                    Id = Guid.NewGuid().ToString(),
//                    ClassId = newClass.Id,

//                    // enum DayOfWeek (0-6) to byte
//                    DayOfWeek = (byte)ruleDto.DayOfWeek,

//                    // Entity, DTO are TimeOnly
//                    StartTime = ruleDto.StartTime,
//                    EndTime = ruleDto.EndTime,

//                    CreatedAt = DateTime.UtcNow,
//                    UpdatedAt = DateTime.UtcNow
//                };
//                await _context.ClassSchedules.AddAsync(newScheduleRule);
//            }

//            // Save all
//            await _context.SaveChangesAsync();

//            // Return to DTO
//            return new ClassDto
//            {
//                Id = newClass.Id,
//                TutorId = newClass.TutorId,
//                Title = newClass.Title,
//                Description = newClass.Description,
//                Price = newClass.Price ?? 0,

//                Status = newClass.Status.ToString(),
//                CreatedAt = newClass.CreatedAt,
//                UpdatedAt = newClass.UpdatedAt,
//                ScheduleRules = createDto.ScheduleRules // Return the same rules
//            };
//        }
//    }
//}