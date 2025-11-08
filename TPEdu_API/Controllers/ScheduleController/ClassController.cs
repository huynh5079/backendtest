using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Schedule.Class;
using BusinessLayer.Service.Interface;
using BusinessLayer.Service.Interface.IScheduleService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers
{
    [Route("tpedu/v1/classes")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _classService;
        private readonly ITutorProfileService _tutorProfileService;

        public ClassController(
            IClassService classService,
            ITutorProfileService tutorProfileService)
        {
            _classService = classService;
            _tutorProfileService = tutorProfileService;
        }

        #region POST
        [HttpPost]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassDto createDto)
        {
            var userId = User.RequireUserId();
            var tutorProfileId = await _tutorProfileService.GetTutorProfileIdByUserIdAsync(userId);

            if (string.IsNullOrEmpty(tutorProfileId))
            {
                // SỬA LỖI Ở ĐÂY: Dùng StatusCode() để set 403
                // và .Fail() chỉ với 1 tham số làm body.
                return StatusCode(StatusCodes.Status403Forbidden,
                    ApiResponse<object>.Fail("Người dùng chưa được cấp phép làm gia sư."));
            }

            var createdClass = await _classService.CreateRecurringClassScheduleAsync(tutorProfileId, createDto);

            return CreatedAtAction(
                nameof(GetClassById),
                new { id = createdClass.Id },
                ApiResponse<ClassDto>.Ok(createdClass));
        }
        #endregion

        #region GET
        [HttpGet("available")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAvailableClasses()
        {
            var classes = await _classService.GetAvailableClassesAsync();
            return Ok(ApiResponse<IEnumerable<ClassDto>>.Ok(classes));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetClassById(string id)
        {
            var classDetail = await _classService.GetClassByIdAsync(id);
            return Ok(ApiResponse<ClassDto>.Ok(classDetail));
        }

        [HttpGet("my-classes")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> GetMyClasses()
        {
            var tutorUserId = User.RequireUserId();
            var classes = await _classService.GetMyClassesAsync(tutorUserId);
            return Ok(ApiResponse<IEnumerable<ClassDto>>.Ok(classes));
        }
        #endregion

        #region PUT
        [HttpPut("{id}")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> UpdateClass(string id, [FromBody] UpdateClassDto dto)
        {
            var tutorUserId = User.RequireUserId();
            var updatedClass = await _classService.UpdateClassAsync(tutorUserId, id, dto);
            return Ok(ApiResponse<ClassDto>.Ok(updatedClass));
        }

        [HttpPut("{id}/schedules")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> UpdateClassSchedule(string id, [FromBody] UpdateClassScheduleDto dto)
        {
            var tutorUserId = User.RequireUserId();
            await _classService.UpdateClassScheduleAsync(tutorUserId, id, dto);
            return Ok(ApiResponse<object>.Ok(null, "Cập nhật lịch học thành công."));
        }
        #endregion

        #region DELETE
        [HttpDelete("{id}")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> DeleteClass(string id)
        {
            var tutorUserId = User.RequireUserId();
            await _classService.DeleteClassAsync(tutorUserId, id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa lớp học thành công."));
        }
        #endregion
    }
}