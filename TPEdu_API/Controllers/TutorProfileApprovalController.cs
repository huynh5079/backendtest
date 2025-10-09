using BusinessLayer.DTOs.Admin.TutorProfileApproval;
using BusinessLayer.DTOs.API;
using BusinessLayer.Helper;
using BusinessLayer.Service;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers
{
    [ApiController]
    [Route("tpedu/v1/admin/tutors-profile-approval")]
    [Authorize(Roles = "Admin")]
    public class TutorProfileApprovalController : ControllerBase
    {
        private readonly ITutorProfileApprovalService _svc;
        public TutorProfileApprovalController(ITutorProfileApprovalService svc) => _svc = svc;

        /// <summary>
        /// Danh sách gia sư đang chờ duyệt
        /// </summary>
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var data = await _svc.GetPendingAsync();
            return Ok(ApiResponse<object>.Ok(data, "lấy danh sách thành công"));
        }

        /// <summary>
        /// Xem chi tiết hồ sơ của 1 gia sư theo UserId
        /// </summary>
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetDetail(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("userId không hợp lệ");

            var detail = await _svc.GetDetailAsync(userId);
            if (detail == null)
                throw new KeyNotFoundException("không tìm thấy hồ sơ");

            return Ok(ApiResponse<object>.Ok(detail, "xem thông tin thành công"));
        }

        /// <summary>
        /// Duyệt hồ sơ gia sư
        /// </summary>
        [HttpPost("{userId}/approve")]
        public async Task<IActionResult> Approve(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("userId không hợp lệ");

            var adminId = User.RequireUserId(); // ném 401 nếu thiếu uid

            var (ok, msg) = await _svc.ApproveAsync(userId, adminId);
            if (!ok) throw new InvalidOperationException(msg);

            return Ok(ApiResponse<object>.Ok(new { }, msg));
        }

        /// <summary>
        /// Từ chối hồ sơ gia sư (có thể kèm lý do)
        /// </summary>
        [HttpPost("{userId}/reject")]
        public async Task<IActionResult> Reject(string userId, [FromBody] RejectTutorRequest req)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("userId không hợp lệ");
            if (!ModelState.IsValid)
                throw new ArgumentException("dữ liệu không hợp lệ");

            var adminId = User.RequireUserId();

            var (ok, msg) = await _svc.RejectAsync(userId, adminId, req?.Reason);
            if (!ok) throw new InvalidOperationException(msg);

            return Ok(ApiResponse<object>.Ok(new { }, msg));
        }
    }
}
