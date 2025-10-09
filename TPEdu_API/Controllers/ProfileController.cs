using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Profile;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers
{
    [ApiController]
    [Route("tpedu/v1/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _svc;

        public ProfileController(IProfileService svc) => _svc = svc;

        [HttpGet]
        public async Task<IActionResult> GetMine()
        {
            var uid = User.RequireUserId(); // nếu thiếu => 401 do middleware map
            var dto = await _svc.GetMyProfileAsync(uid);
            if (dto == null) throw new KeyNotFoundException("không tìm thấy hồ sơ");
            return Ok(ApiResponse<object>.Ok(dto, "xem thông tin thành công"));
        }

        [HttpPut("student")]
        public async Task<IActionResult> UpdateStudent([FromBody] UpdateStudentProfileRequest req)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("dữ liệu cập nhật không hợp lệ");

            var uid = User.RequireUserId();
            await _svc.UpdateStudentAsync(uid, req);
            return Ok(ApiResponse<object>.Ok(new { }, "cập nhật thành công"));
        }

        [HttpPut("parent")]
        public async Task<IActionResult> UpdateParent([FromBody] UpdateParentProfileRequest req)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("dữ liệu cập nhật không hợp lệ");

            var uid = User.RequireUserId();
            await _svc.UpdateParentAsync(uid, req);
            return Ok(ApiResponse<object>.Ok(new { }, "cập nhật thành công"));
        }

        [HttpPut("tutor")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(200_000_000)]
        public async Task<IActionResult> UpdateTutor([FromForm] UpdateTutorProfileRequest req, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("dữ liệu cập nhật không hợp lệ");

            var uid = User.RequireUserId();
            await _svc.UpdateTutorAsync(uid, req, ct);
            return Ok(ApiResponse<object>.Ok(new { }, "cập nhật thành công"));
        }
    }
}
