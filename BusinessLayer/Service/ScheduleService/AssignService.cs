using BusinessLayer.DTOs.Schedule.ClassSchedule; // RecurringScheduleRuleDto/ClassDto
using BusinessLayer.Service.Interface.IScheduleService;
using DataLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessLayer.Service.ScheduleService
{
    //public class AssignService : IAssignService
    //{
    //    private readonly TpeduContext _context;

    //    public AssignService(TpeduContext context)
    //    {
    //        _context = context;
    //    }

    //    public async Task<ClassDto> AssignRecurringClassAsync(string studentId, string classId)
    //    {
    //        var executionStrategy = _context.Database.CreateExecutionStrategy();
    //        return await executionStrategy.ExecuteAsync(async () =>
    //        {
    //            var targetClass = await _context.Classes
    //                .Include(c => c.ClassSchedules)
    //                .FirstOrDefaultAsync(c => c.Id == classId && c.DeletedAt == null);

    //            // --- Validations ---
    //            if (targetClass == null) throw new ArgumentException($"Không tìm thấy lớp học với ID '{classId}'.");
    //            if (targetClass.Status != "PENDING") throw new ArgumentException($"Lớp học '{targetClass.Title}' không ở trạng thái chờ ghi danh (PENDING).");
    //            if (targetClass.TutorId == null) throw new ArgumentException($"Lớp học '{targetClass.Title}' không có gia sư.");
    //            if (!targetClass.ClassSchedules.Any()) throw new ArgumentException($"Lớp học '{targetClass.Title}' không có lịch học lặp lại được định nghĩa.");
    //            // --- End Validations ---

    //            // Insert ClassAssign record
    //            #region Fix 1: Sửa thuộc tính ClassAssign
    //            var newAssignment = new ClassAssign
    //            {
    //                Id = Guid.NewGuid().ToString(),
    //                ClassId = classId,
    //                StudentId = studentId,
    //                EnrolledAt = DateTime.UtcNow,
    //                ApprovalStatus = DataLayer.Enum.ApprovalStatus.Approved,       // "Pending"
    //                PaymentStatus = DataLayer.Enum.PaymentStatus.Pending          // "Paid"
    //            };
    //            #endregion Fix 1
    //            await _context.ClassAssigns.AddAsync(newAssignment);

    //            // Find lesson slots based on recurring schedule rules
    //            var lessonSlots = await FindAvailableLessonSlots(
    //                        targetClass.ClassSchedules.ToList(),
    //                        targetClass.TotalSessions,
    //                        DateTime.UtcNow, // Start searching from now
    //                        targetClass.TutorId); // <--- Add TutorId

    //            // Check for schedule conflicts
    //            await CheckForScheduleConflictsAsync(targetClass.TutorId, lessonSlots);
    //            // Use the above function only for fixed conflicts check

    //            // Insert Lessons and ScheduleEntries
    //            var newLessons = new List<Lesson>();
    //            var newScheduleEntries = new List<ScheduleEntry>();

    //            foreach (var slot in lessonSlots)
    //            {
    //                #region Fix 2: Bỏ StartTime/EndTime khỏi Lesson
    //                var newLesson = new Lesson
    //                {
    //                    Id = Guid.NewGuid().ToString(),
    //                    ClassId = classId,
    //                    // Title = $"Buổi học {newLessons.Count + 1}",
    //                    Status = "SCHEDULED"
    //                };
    //                #endregion Fix 2
    //                newLessons.Add(newLesson);

    //                // ScheduleEntry keeps the actual time slot
    //                var newEntry = new ScheduleEntry
    //                {
    //                    Id = Guid.NewGuid().ToString(),
    //                    TutorId = targetClass.TutorId,
    //                    StartTime = slot.StartTimeUtc,
    //                    EndTime = slot.EndTimeUtc,
    //                    EntryType = "LESSON",
    //                    LessonId = newLesson.Id,
    //                    BlockId = null
    //                };
    //                newScheduleEntries.Add(newEntry);
    //            }

    //            await _context.Lessons.AddRangeAsync(newLessons);
    //            await _context.ScheduleEntries.AddRangeAsync(newScheduleEntries);

    //            // Update class status
    //            targetClass.Status = "ACTIVE";
    //            targetClass.UpdatedAt = DateTime.UtcNow;

    //            // Save all changes
    //            await _context.SaveChangesAsync();


    //            // Return the assigned class details
    //            #region Fix 3: Sửa cách chuyển đổi kiểu trong mapping trả về
    //            return new ClassDto
    //            {
    //                Id = targetClass.Id,
    //                TutorId = targetClass.TutorId,
    //                Title = targetClass.Title,
    //                Description = targetClass.Description,
    //                //SubjectId = targetClass.SubjectId ?? "",
    //                //TotalSessions = targetClass.TotalSessions,
    //                //EducationLevelId = targetClass.EducationLevelId ?? "",
    //                Price = targetClass.Price ?? 0,
    //                Status = targetClass.Status,
    //                CreatedAt = targetClass.CreatedAt,
    //                UpdatedAt = targetClass.UpdatedAt,
    //                ScheduleRules = targetClass.ClassSchedules.Select(rs => new RecurringScheduleRuleDto
    //                {
    //                    DayOfWeek = (DayOfWeek)rs.DayOfWeek, // Change byte to DayOfWeek
    //                    // Note: ScheduleRules in ClassDto use TimeOnly
    //                    // If ClassDto.ScheduleRules use Timespan, we can directly assign
    //                    StartTime = rs.StartTime, // Convert TimeOnly
    //                    EndTime = rs.EndTime    // Convert TimeOnly
    //                }).ToList()
    //            };
    //            #endregion Fix 3
    //        });
    //    }


    //    // --- Helper find null Timeslot ---
    //    private async Task<List<(DateTime StartTimeUtc, DateTime EndTimeUtc)>> FindAvailableLessonSlots(
    //        List<ClassSchedule> rules,
    //        int totalSessions,
    //        DateTime searchStartDate,
    //        string tutorId) // Add tutorId to check conflict
    //    {
    //        var foundSlots = new List<(DateTime StartTimeUtc, DateTime EndTimeUtc)>();
    //        var currentDate = searchStartDate.Date;
    //        var rulesDict = rules.ToDictionary(r => (DayOfWeek)r.DayOfWeek, r => (r.StartTime, r.EndTime));
    //        int safetyCounter = 0; // Avvoid infinite loop
    //        int maxSearchDays = 90; // Restrict to search within a certain period

    //        while (foundSlots.Count < totalSessions && safetyCounter < maxSearchDays)
    //        {
    //            var currentDayOfWeek = currentDate.DayOfWeek;

    //            if (rulesDict.TryGetValue(currentDayOfWeek, out var timeRule))
    //            {
    //                var potentialStartTime = currentDate.Add(timeRule.StartTime.ToTimeSpan()).ToUniversalTime();
    //                var potentialEndTime = currentDate.Add(timeRule.EndTime.ToTimeSpan()).ToUniversalTime();

    //                // Only consider slots after the search start date
    //                if (potentialStartTime >= searchStartDate.ToUniversalTime())
    //                {
    //                    // *** Check Confllict ***
    //                    bool isConflict = await _context.ScheduleEntries
    //                        .AnyAsync(se => se.TutorId == tutorId &&
    //                                         se.DeletedAt == null &&
    //                                         se.StartTime < potentialEndTime &&
    //                                         se.EndTime > potentialStartTime);

    //                    if (!isConflict)
    //                    {
    //                        // If no conflict, add to found slots
    //                        foundSlots.Add((potentialStartTime, potentialEndTime));
    //                    }
    //                    // else: If conflict, just skip this slot
    //                }
    //            }
    //            currentDate = currentDate.AddDays(1);
    //            safetyCounter++;
    //        }

    //        // After searching, check if we found enough slots
    //        if (foundSlots.Count < totalSessions)
    //        {
    //            throw new InvalidOperationException($"Không thể tìm đủ {totalSessions} buổi học trống cho gia sư trong vòng {maxSearchDays} ngày tới.");
    //        }

    //        return foundSlots;
    //    }

    //    // --- Helper Checck confilct ---
    //    private async Task CheckForScheduleConflictsAsync(
    //        string tutorId, List<(DateTime StartTimeUtc, DateTime EndTimeUtc)> slotsToCheck)
    //    {
    //        if (!slotsToCheck.Any()) return;
    //        var minStartTime = slotsToCheck.Min(s => s.StartTimeUtc);
    //        var maxEndTime = slotsToCheck.Max(s => s.EndTimeUtc);
    //        var existingEntries = await _context.ScheduleEntries
    //            .Where(se => se.TutorId == tutorId &&
    //                         se.DeletedAt == null &&
    //                         se.StartTime < maxEndTime &&
    //                         se.EndTime > minStartTime)
    //            .Select(se => new { se.StartTime, se.EndTime })
    //            .ToListAsync();
    //        foreach (var newSlot in slotsToCheck)
    //        {
    //            var hasConflict = existingEntries.Any(existing =>
    //                newSlot.StartTimeUtc < existing.EndTime &&
    //                newSlot.EndTimeUtc > existing.StartTime
    //            );
    //            if (hasConflict)
    //            {
    //                var conflictingExistingSlot = existingEntries.First(existing =>
    //                    newSlot.StartTimeUtc < existing.EndTime &&
    //                    newSlot.EndTimeUtc > existing.StartTime);
    //                throw new InvalidOperationException(
    //                    $"Xung đột lịch! Không thể đặt buổi học vào lúc {newSlot.StartTimeUtc.ToLocalTime()} " +
    //                    $"(giờ địa phương) vì gia sư đã có lịch từ {conflictingExistingSlot.StartTime.ToLocalTime()} " +
    //                    $"đến {conflictingExistingSlot.EndTime.ToLocalTime()}."
    //                );
    //            }
    //        }
    //    }
    //}

    public class AssignService : IAssignService
    {
        public async Task<ClassDto> AssignRecurringClassAsync(string studentId, string classId)
        {
            return null;
        }
    }
}