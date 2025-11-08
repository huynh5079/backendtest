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
        public ClassScheduleService(
            IScheduleUnitOfWork uow,
            TpeduContext context)
        {
            _uow = uow;
            _context = context;
        }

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

        private ClassDto MapToClassDto(Class cls, List<RecurringScheduleRuleDto> rules)
        {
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
    } 
}