using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Profile;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace TPEdu_API.Controllers
{
    [ApiController]
    [Route("tpedu/v1/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _svc;

        public ProfileController(IProfileService svc) => _svc = svc;

        private string RequireUserId()
        {
            var uid = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(uid)) throw new InvalidOperationException("Không tìm thấy uid trong token");
            return uid;
        }

        // GET /tpedu/v1/profile
        [HttpGet]
        public async Task<IActionResult> GetMine()
        {
            try
            {
                var uid = RequireUserId();
                var dto = await _svc.GetMyProfileAsync(uid);
                return Ok(ApiResponse<object>.Ok(dto, "xem thông tin thành công"));
            }
            catch (Exception ex)
            {
                return Ok(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // PUT /tpedu/v1/profile/student
        [HttpPut("student")]
        public async Task<IActionResult> UpdateStudent([FromBody] UpdateStudentProfileRequest req)
        {
            try
            {
                var uid = RequireUserId();
                await _svc.UpdateStudentAsync(uid, req);
                return Ok(ApiResponse<object>.Ok(new { }, "cập nhật thành công"));
            }
            catch (Exception ex)
            {
                return Ok(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // PUT /tpedu/v1/profile/parent
        [HttpPut("parent")]
        public async Task<IActionResult> UpdateParent([FromBody] UpdateParentProfileRequest req)
        {
            try
            {
                var uid = RequireUserId();
                await _svc.UpdateParentAsync(uid, req);
                return Ok(ApiResponse<object>.Ok(new { }, "cập nhật thành công"));
            }
            catch (Exception ex)
            {
                return Ok(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // PUT /tpedu/v1/profile/tutor  (multipart để đổi avatar + add certificates)
        [HttpPut("tutor")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(200_000_000)]
        public async Task<IActionResult> UpdateTutor([FromForm] UpdateTutorProfileRequest req, CancellationToken ct)
        {
            try
            {
                var uid = RequireUserId();
                await _svc.UpdateTutorAsync(uid, req, ct);
                return Ok(ApiResponse<object>.Ok(new { }, "cập nhật thành công"));
            }
            catch (Exception ex)
            {
                return Ok(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}
