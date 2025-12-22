using BusinessLayer.DTOs.API;
using BusinessLayer.Helper;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TPEdu_API.Controllers
{
    /// <summary>
    /// Controller cho Tutor Dashboard - yêu cầu đăng nhập với role Tutor
    /// </summary>
    [ApiController]
    [Route("tpedu/v1/tutor")]
    [Authorize(Roles = "Tutor")]
    public class TutorDashboardController : ControllerBase
    {
        private readonly ITutorDashboardService _svc;

        public TutorDashboardController(ITutorDashboardService svc)
        {
            _svc = svc;
        }

        /// <summary>
        /// Lấy thống kê cho Tutor Dashboard
        /// GET /tpedu/v1/tutor/dashboard
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStatistics()
        {
            var tutorUserId = User.RequireUserId();
            var stats = await _svc.GetDashboardStatisticsAsync(tutorUserId);
            return Ok(ApiResponse<object>.Ok(stats, "Lấy thống kê dashboard thành công"));
        }
    }
}
