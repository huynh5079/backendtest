using BusinessLayer.DTOs.Admin.Subject;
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
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _svc;
        public SubjectController(ISubjectService svc)
        {
            _svc = svc;
        }

        [HttpGet("subjects")]
        public async Task<IActionResult> GetSubjects([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var rs = await _svc.GetSubjectsPagedAsync(search, page, pageSize);
            return Ok(ApiResponse<object>.Ok(rs, "lấy danh sách thành công"));
        }

        [HttpGet("subjects/{id}")]
        public async Task<IActionResult> GetSubject(string id)
        {
            var s = await _svc.GetSubjectAsync(id);
            if (s == null) return NotFound(ApiResponse<object>.Fail("không tìm thấy"));
            return Ok(ApiResponse<object>.Ok(s, "xem chi tiết thành công"));
        }

        [HttpPost("add/subjects")]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectRequest req)
        {
            var (ok, msg, data) = await _svc.CreateSubjectAsync(req);
            if (!ok) return BadRequest(ApiResponse<object>.Fail(msg));
            return Ok(ApiResponse<object>.Ok(data, msg));
        }

        [HttpPut("update/subjects/{id}")]
        public async Task<IActionResult> UpdateSubject(string id, [FromBody] UpdateSubjectRequest req)
        {
            var (ok, msg, data) = await _svc.UpdateSubjectAsync(id, req);
            if (!ok) return BadRequest(ApiResponse<object>.Fail(msg));
            return Ok(ApiResponse<object>.Ok(data, msg));
        }

        [HttpDelete("delete/subjects/{id}")]
        public async Task<IActionResult> DeleteSubject(string id)
        {
            var (ok, msg) = await _svc.DeleteSubjectAsync(id);
            if (!ok) return BadRequest(ApiResponse<object>.Fail(msg));
            return Ok(ApiResponse<object>.Ok(new { }, msg));
        }
    }
}
