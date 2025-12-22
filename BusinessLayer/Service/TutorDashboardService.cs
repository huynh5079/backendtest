using BusinessLayer.DTOs.Tutor;
using BusinessLayer.Helper;
using BusinessLayer.Service.Interface;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessLayer.Service
{
    /// <summary>
    /// Service lấy thống kê cho Tutor Dashboard
    /// </summary>
    public class TutorDashboardService : ITutorDashboardService
    {
        private readonly IUnitOfWork _uow;

        public TutorDashboardService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TutorDashboardDto> GetDashboardStatisticsAsync(string tutorUserId)
        {
            // Lấy TutorProfile từ UserId
            var tutorProfile = await _uow.TutorProfiles.GetByUserIdAsync(tutorUserId);
            if (tutorProfile == null)
                throw new InvalidOperationException("Không tìm thấy thông tin gia sư");

            var tutorProfileId = tutorProfile.Id;
            var now = DateTimeHelper.VietnamNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var startOfWeek = now.AddDays(-(int)now.DayOfWeek); // Sunday

            // ===== Part 1: Basic Statistics =====
            
            // Số lớp đang dạy (Status = Ongoing)
            var activeClasses = await _uow.Classes.GetAllAsync(
                c => c.TutorId == tutorProfileId && c.Status == ClassStatus.Ongoing);
            var totalActiveClasses = activeClasses.Count();

            // Tổng số học viên trong các lớp đang dạy
            var totalStudents = activeClasses.Sum(c => c.CurrentStudentCount);

            // Tổng thu nhập tháng này (từ Escrow đã release)
            var monthlyIncome = await GetMonthlyIncomeAsync(tutorUserId, startOfMonth);

            // ===== Part 2: Lesson Statistics =====
            
            // Số buổi dạy trong tuần này
            var lessonsThisWeek = await GetLessonCountAsync(tutorProfileId, startOfWeek, now);
            
            // Số buổi dạy trong tháng này
            var lessonsThisMonth = await GetLessonCountAsync(tutorProfileId, startOfMonth, now);

            // ===== Part 3: Student Statistics =====
            
            // Học viên đang học hiện tại (trong các lớp Ongoing)
            var activeStudents = totalStudents; // Cùng với totalStudents

            // Học viên mới trong tháng (ClassAssign được approved trong tháng)
            var newStudentsThisMonth = await GetNewStudentsThisMonthAsync(tutorProfileId, startOfMonth);

            return new TutorDashboardDto
            {
                TotalActiveClasses = totalActiveClasses,
                TotalStudents = totalStudents,
                MonthlyIncome = monthlyIncome,
                LessonsThisWeek = lessonsThisWeek,
                LessonsThisMonth = lessonsThisMonth,
                ActiveStudents = activeStudents,
                NewStudentsThisMonth = newStudentsThisMonth
            };
        }

        private async Task<decimal> GetMonthlyIncomeAsync(string tutorUserId, DateTime startOfMonth)
        {
            // Lấy wallet của tutor
            var wallet = await _uow.Wallets.GetByUserIdAsync(tutorUserId);
            if (wallet == null) return 0;

            // Lấy các transaction PayoutIn trong tháng (tiền tutor nhận được)
            var transactions = await _uow.Transactions.GetAllAsync(
                t => t.WalletId == wallet.Id 
                    && t.Type == TransactionType.PayoutIn
                    && t.Status == TransactionStatus.Succeeded
                    && t.CreatedAt >= startOfMonth);

            return transactions.Sum(t => t.Amount);
        }

        private async Task<int> GetLessonCountAsync(string tutorProfileId, DateTime from, DateTime to)
        {
            // Lấy các lớp của tutor
            var classes = await _uow.Classes.GetAllAsync(c => c.TutorId == tutorProfileId);
            var classIds = classes.Select(c => c.Id).ToList();

            if (!classIds.Any()) return 0;

            // Đếm số lesson trong khoảng thời gian (qua ScheduleEntry vì Lesson không có StartTime)
            var lessons = await _uow.Lessons.GetAllAsync(
                l => classIds.Contains(l.ClassId!) 
                    && l.CreatedAt >= from 
                    && l.CreatedAt <= to
                    && l.Status != LessonStatus.CANCELLED);

            return lessons.Count();
        }

        private async Task<int> GetNewStudentsThisMonthAsync(string tutorProfileId, DateTime startOfMonth)
        {
            // Lấy các lớp của tutor
            var classes = await _uow.Classes.GetAllAsync(c => c.TutorId == tutorProfileId);
            var classIds = classes.Select(c => c.Id).ToList();

            if (!classIds.Any()) return 0;

            // Đếm ClassAssign được tạo trong tháng
            var classAssigns = await _uow.ClassAssigns.GetAllAsync(
                ca => classIds.Contains(ca.ClassId!) 
                    && ca.CreatedAt >= startOfMonth
                    && ca.ApprovalStatus == ApprovalStatus.Approved);

            // Đếm số unique student
            return classAssigns.Select(ca => ca.StudentId).Distinct().Count();
        }
    }
}
