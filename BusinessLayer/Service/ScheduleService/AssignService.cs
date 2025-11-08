using BusinessLayer.DTOs.Schedule.ClassSchedule; // RecurringScheduleRuleDto/ClassDto
using BusinessLayer.Service.Interface;
using BusinessLayer.Service.Interface.IScheduleService;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction.Schedule;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessLayer.Service.ScheduleService
{
    public class AssignService : IAssignService
    {
        private readonly TpeduContext _context;
        private readonly IScheduleUnitOfWork _uow;
        private readonly IStudentProfileService _studentProfileService;
        private readonly IScheduleGenerationService _scheduleGenerationService;

        public AssignService(
            TpeduContext context,
            IScheduleUnitOfWork uow,
            IStudentProfileService studentProfileService,
            IScheduleGenerationService scheduleGenerationService)
        {
            _context = context;
            _uow = uow;
            _studentProfileService = studentProfileService;
            _scheduleGenerationService = scheduleGenerationService;
        }

        public async Task<ClassDto> AssignRecurringClassAsync(string studentUserId, string classId)
        {
            var studentProfileId = await _studentProfileService.GetStudentProfileIdByUserIdAsync(studentUserId);
            if (studentProfileId == null)
                throw new UnauthorizedAccessException("Tài khoản học sinh không hợp lệ.");

            Class targetClass = null;
            var executionStrategy = _context.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 1. Load dữ liệu (Class và các Rules của nó)
                    targetClass = await _uow.Classes.GetAsync(
                        filter: c => c.Id == classId,
                        includes: q => q.Include(c => c.ClassSchedules) // <-- Load các Rules
                    );

                    // 2. Validation
                    if (targetClass == null)
                        throw new KeyNotFoundException($"Không tìm thấy lớp học với ID '{classId}'.");

                    // Chỉ cho phép ghi danh khi "Pending" hoặc "Active"
                    if (targetClass.Status != ClassStatus.Pending && targetClass.Status != ClassStatus.Active)
                        throw new InvalidOperationException($"Không thể ghi danh. Lớp học này đang ở trạng thái '{targetClass.Status}'.");

                    if (targetClass.CurrentStudentCount >= targetClass.StudentLimit)
                        throw new InvalidOperationException("Lớp học đã đủ số lượng học sinh.");

                    // Kiểm tra xem đã ghi danh chưa
                    var existingAssignment = await _uow.ClassAssigns.GetAsync(
                        a => a.StudentId == studentProfileId && a.ClassId == classId);

                    if (existingAssignment != null)
                        throw new InvalidOperationException("Bạn đã ghi danh vào lớp học này rồi.");

                    // 3. (┛ ಠДಠ)┛彡┻━┻ 
                    //    KHOẢNG TRỐNG CHO VÍ (Đúng như bạn dặn)
                    // 
                    //    Tại đây, bạn sẽ gọi WalletService để trừ tiền
                    //    (Ví dụ: await _walletService.DebitAsync(studentProfileId, targetClass.Price ?? 0);)
                    //
                    //    (Tạm thời giả định là thanh toán thành công)
                    // (┛ ಠДಠ)┛彡┻━┻

                    // 4. Tạo ClassAssign (Ghi danh)
                    var newAssignment = new ClassAssign
                    {
                        Id = Guid.NewGuid().ToString(),
                        ClassId = classId,
                        StudentId = studentProfileId,
                        PaymentStatus = PaymentStatus.Paid, // Giả định đã thanh toán
                        ApprovalStatus = ApprovalStatus.Approved, // Ghi danh trực tiếp
                        EnrolledAt = DateTime.UtcNow
                    };
                    await _uow.ClassAssigns.CreateAsync(newAssignment); // Không save

                    // 5. Cập nhật Class
                    targetClass.CurrentStudentCount++;
                    // Nếu là học sinh đầu tiên -> Kích hoạt lớp, bắt đầu tạo lịch
                    if (targetClass.Status == ClassStatus.Pending)
                    {
                        targetClass.Status = ClassStatus.Ongoing;
                    }
                    // Nếu đủ học sinh, cũng set là Ongoing (đang học)
                    else if (targetClass.CurrentStudentCount == targetClass.StudentLimit)
                    {
                        targetClass.Status = ClassStatus.Ongoing;
                    }
                    else
                    {
                        // Nếu chưa đủ, vẫn là Active
                        targetClass.Status = ClassStatus.Active;
                    }

                    await _uow.Classes.UpdateAsync(targetClass); // Không save

                    // 6. TẠO LỊCH (Chỉ tạo 1 lần duy nhất khi HS đầu tiên ghi danh)
                    if (targetClass.CurrentStudentCount == 1)
                    {
                        await _scheduleGenerationService.GenerateScheduleFromClassAsync(
                            targetClass.Id,
                            targetClass.TutorId,
                            targetClass.ClassStartDate ?? DateTime.UtcNow,
                            targetClass.ClassSchedules // <-- Dùng Rules (đã Include)
                        );
                    }

                    // 7. Save tất cả 1 lần
                    await _uow.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
            return MapToClassDto(targetClass!); // Chắc chắn không null
        }

        // ... (Hàm AssignRecurringClassAsync đã có)

        /// <summary>
        /// [TRANSACTION LÕI] Học sinh rút khỏi một lớp học.
        /// </summary>
        public async Task<bool> WithdrawFromClassAsync(string studentUserId, string classId)
        {
            var studentProfileId = await _studentProfileService.GetStudentProfileIdByUserIdAsync(studentUserId);
            if (studentProfileId == null)
                throw new UnauthorizedAccessException("Tài khoản học sinh không hợp lệ.");

            var executionStrategy = _context.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 1. Load ClassAssign (Bản ghi danh)
                    var assignment = await _uow.ClassAssigns.GetAsync(
                        a => a.StudentId == studentProfileId && a.ClassId == classId);

                    if (assignment == null)
                        throw new KeyNotFoundException("Bạn chưa ghi danh vào lớp học này.");

                    // 2. Load Class (Lớp học)
                    var targetClass = await _uow.Classes.GetByIdAsync(classId);
                    if (targetClass == null)
                        throw new KeyNotFoundException("Không tìm thấy lớp học."); // Lỗi lạ

                    // 3. Validation (Kiểm tra trạng thái)
                    if (targetClass.Status == ClassStatus.Pending ||
                        targetClass.Status == ClassStatus.Completed ||
                        targetClass.Status == ClassStatus.Cancelled)
                    {
                        throw new InvalidOperationException($"Không thể rút khỏi lớp học đang ở trạng thái '{targetClass.Status}'.");
                    }

                    //    VÍ (Hoàn tiền)
                    // 
                    //    Tại đây, bạn sẽ gọi WalletService/EscrowService để hoàn tiền
                    //    (Ví dụ: await _paymentService.ProcessWithdrawalRefund(studentProfileId, assignment);)
                    //
                    //    (Tạm thời giả định là hoàn tiền thành công)

                    // 5. Xóa bản ghi danh
                    _context.ClassAssigns.Remove(assignment); // Dùng context để xóa

                    // 6. Cập nhật Class
                    targetClass.CurrentStudentCount--;

                    // Nếu là học sinh cuối cùng rút lui, "reset" lớp về Pending
                    // VÀ xóa tất cả các buổi học (Lesson/ScheduleEntry) CHƯA diễn ra
                    if (targetClass.CurrentStudentCount == 0)
                    {
                        targetClass.Status = ClassStatus.Pending;

                        // Tìm tất cả Lesson/ScheduleEntry TƯƠNG LAI
                        var futureLessons = await _context.Lessons
                            .Where(l => l.ClassId == classId && l.Status == LessonStatus.SCHEDULED)
                            .ToListAsync();

                        if (futureLessons.Any())
                        {
                            var futureLessonIds = futureLessons.Select(l => l.Id).ToList();

                            var futureEntries = await _context.ScheduleEntries
                                .Where(se => futureLessonIds.Contains(se.LessonId))
                                .ToListAsync();

                            // Xóa Entries trước
                            _context.ScheduleEntries.RemoveRange(futureEntries);
                            // Xóa Lessons sau
                            _context.Lessons.RemoveRange(futureLessons);
                        }
                    }

                    await _uow.Classes.UpdateAsync(targetClass); // Không save

                    // 7. Save tất cả 1 lần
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

        // --- Helper ---
        private ClassDto MapToClassDto(Class cls)
        {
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
                Mode = cls.Mode.ToString(),
                ClassStartDate = cls.ClassStartDate,
                OnlineStudyLink = cls.OnlineStudyLink,
                // Không cần trả về ScheduleRules ở đây
            };
        }
    }
}