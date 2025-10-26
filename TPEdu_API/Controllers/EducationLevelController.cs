using BusinessLayer.DTOs.Admin.EducationLevel;
using BusinessLayer.DTOs.API;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TPEdu_API.Controllers
{
    [ApiController]
    [Route("tpedu/v1/admin")]
    [Authorize(Roles = "Admin")]
    public class EducationLevelController : ControllerBase
    {
        private readonly IEducationLevelService _svc;
        public EducationLevelController(IEducationLevelService svc)
        {
            _svc = svc;
        }

        [HttpGet("education-levels")]
        public async Task<IActionResult> GetEducationLevels([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var rs = await _svc.GetEducationLevelsPagedAsync(search, page, pageSize);
            return Ok(ApiResponse<object>.Ok(rs, "lấy danh sách thành công"));
        }

        [HttpGet("education-levels/{id}")]
        public async Task<IActionResult> GetEducationLevel(string id)
        {
            var e = await _svc.GetEducationLevelAsync(id);
            if (e == null) return NotFound(ApiResponse<object>.Fail("không tìm thấy"));
            return Ok(ApiResponse<object>.Ok(e, "xem chi tiết thành công"));
        }

        [HttpPost("add/education-levels")]
        public async Task<IActionResult> CreateEducationLevel([FromBody] CreateEducationLevelRequest req)
        {
            var (ok, msg, data) = await _svc.CreateEducationLevelAsync(req);
            if (!ok) return BadRequest(ApiResponse<object>.Fail(msg));
            return Ok(ApiResponse<object>.Ok(data, msg));
        }

        [HttpPut("update/education-levels/{id}")]
        public async Task<IActionResult> UpdateEducationLevel(string id, [FromBody] UpdateEducationLevelRequest req)
        {
            var (ok, msg, data) = await _svc.UpdateEducationLevelAsync(id, req);
            if (!ok) return BadRequest(ApiResponse<object>.Fail(msg));
            return Ok(ApiResponse<object>.Ok(data, msg));
        }

        [HttpDelete("delete/education-levels/{id}")]
        public async Task<IActionResult> DeleteEducationLevel(string id)
        {
            var (ok, msg) = await _svc.DeleteEducationLevelAsync(id);
            if (!ok) return BadRequest(ApiResponse<object>.Fail(msg));
            return Ok(ApiResponse<object>.Ok(new { }, msg));
        }
    }
}
