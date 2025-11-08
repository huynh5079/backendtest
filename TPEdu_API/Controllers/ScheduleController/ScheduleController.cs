using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Schedule.Class;
using BusinessLayer.DTOs.Schedule.ClassSchedule;
using BusinessLayer.DTOs.Schedule.ScheduleEntry;
using BusinessLayer.Service.Interface;
using BusinessLayer.Service.Interface.IScheduleService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers.ScheduleController
{
    [Route("tpedu/v1/class-schedule")]
    [ApiController]
    [Authorize] // Only authenticated users can access
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleViewService _scheduleViewService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITutorProfileService _tutorProfileService;

        public ScheduleController(IScheduleViewService scheduleViewService)
        {
            _scheduleViewService = scheduleViewService;
        }


        #region POST
        [HttpPost]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> GetTutorSchedule(string tutorId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            // Validation cơ bản
            if (endDate < startDate)
            {
                return BadRequest(new { message = "End date must be on or after start date." });
            }
            if (tutorId == null || tutorId.Trim() == "")
            {
                return BadRequest(new { message = "TutorId is required." });
            }
            try
            {
                var schedule = await _scheduleViewService.GetTutorScheduleAsync(tutorId, startDate, endDate);
                return Ok(schedule);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting schedule for tutor {tutorId}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred while retrieving the schedule." });
            }
        }
        #endregion

        #region GET (Mới)
        /// <summary>
        /// [Public] Lấy danh sách các lớp học đang chờ (Pending/Active)
        /// </summary>
        [HttpGet("available")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAvailableClasses()
        {
            var classes = await _classScheduleService.GetAvailableClassesAsync();
            return Ok(ApiResponse<IEnumerable<ClassDto>>.Ok(classes));
        }

        /// <summary>
        /// [Public] Lấy chi tiết một lớp học
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetClassById(string id)
        {
            var classDetail = await _classScheduleService.GetClassByIdAsync(id);
            return Ok(ApiResponse<ClassDto>.Ok(classDetail));
        }

        /// <summary>
        /// [Tutor] Lấy danh sách các lớp học CỦA TÔI
        /// </summary>
        [HttpGet("my-classes")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> GetMyClasses()
        {
            var tutorUserId = User.RequireUserId();
            var classes = await _classScheduleService.GetMyClassesAsync(tutorUserId);
            return Ok(ApiResponse<IEnumerable<ClassDto>>.Ok(classes));
        }
        #endregion

        #region PUT (Mới)
        /// <summary>
        /// [Tutor] Cập nhật thông tin lớp học (khi còn Pending)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> UpdateClass(string id, [FromBody] UpdateClassDto dto)
        {
            var tutorUserId = User.RequireUserId();
            var updatedClass = await _classScheduleService.UpdateClassAsync(tutorUserId, id, dto);
            return Ok(ApiResponse<ClassDto>.Ok(updatedClass));
        }

        /// <summary>
        /// [Tutor] Cập nhật lịch học (rules) của lớp (khi còn Pending)
        /// </summary>
        [HttpPut("{id}/schedules")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> UpdateClassSchedule(string id, [FromBody] UpdateClassScheduleDto dto)
        {
            var tutorUserId = User.RequireUserId();
            await _classScheduleService.UpdateClassScheduleAsync(tutorUserId, id, dto);
            return Ok(ApiResponse<object>.Ok(null, "Cập nhật lịch học thành công."));
        }
        #endregion

        #region DELETE (Mới)
        /// <summary>
        /// [Tutor] Xóa một lớp học (khi còn Pending)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> DeleteClass(string id)
        {
            var tutorUserId = User.RequireUserId();
            await _classScheduleService.DeleteClassAsync(tutorUserId, id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa lớp học thành công."));
        }
        #endregion
    }
}
