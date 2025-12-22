using BusinessLayer.DTOs.Tutor;
using System.Threading.Tasks;

namespace BusinessLayer.Service.Interface
{
    /// <summary>
    /// Service cho Tutor Dashboard thống kê
    /// </summary>
    public interface ITutorDashboardService
    {
        /// <summary>
        /// Lấy thống kê dashboard cho tutor
        /// </summary>
        /// <param name="tutorUserId">User ID của tutor</param>
        /// <returns>Thống kê dashboard</returns>
        Task<TutorDashboardDto> GetDashboardStatisticsAsync(string tutorUserId);
    }
}
