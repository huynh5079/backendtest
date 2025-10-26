using BusinessLayer.DTOs.API;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TPEdu_API.Controllers
{
    [ApiController]
    [Route("tpedu/v1/tutor")]
    public class PublicTutorController : ControllerBase
    {
        private readonly IPublicTutorService _svc;
        public PublicTutorController(IPublicTutorService svc) => _svc = svc;

        // GET tpedu/v1/tutor?page=1
        [HttpGet]
        public async Task<IActionResult> GetApprovedTutors([FromQuery] int page = 1)
        {
            var rs = await _svc.GetApprovedTutorsPagedAsync(page, 6);
            if (!rs.Data.Any())
                return NotFound(ApiResponse<object>.Fail("không tìm thấy"));

            var data = rs.Data.Select(x => new
            {
                tutorId = x.TutorId,
                username = x.Username,
                email = x.Email,
                teachingSubjects = x.TeachingSubjects,
                teachingLevel = x.TeachingLevel,
                createDate = x.CreateDate,
                avatarUrl = x.AvatarUrl
            });

            return Ok(ApiResponse<object>.Ok(data, "lấy danh sách thành công"));
        }

        // GET tpedu/v1/tutor/detail/:id
        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetTutorDetail(string id)
        {
            var detail = await _svc.GetApprovedTutorDetailAsync(id);
            if (detail == null)
                return NotFound(ApiResponse<object>.Fail("không tìm thấy"));

            return Ok(ApiResponse<object>.Ok(detail, "lấy danh sách thành công"));
        }
    }
}
