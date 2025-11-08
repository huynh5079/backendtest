using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Schedule.ScheduleEntry;
using BusinessLayer.Service.Interface.IScheduleService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TPEdu_API.Controllers.ScheduleController
{
    [Route("tpedu/v1/schedules")]
    [ApiController]
    [Authorize]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleViewService _scheduleViewService;

        public ScheduleController(IScheduleViewService scheduleViewService)
        {
            _scheduleViewService = scheduleViewService;
        }

        #region GET
        [HttpGet("tutor/{tutorId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTutorSchedule(string tutorId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (endDate < startDate)
            {
                // SỬA LỖI Ở ĐÂY: Dùng BadRequest() (set 400)
                // và .Fail() chỉ với 1 tham số làm body.
                return BadRequest(ApiResponse<object>.Fail("Ngày kết thúc phải sau ngày bắt đầu."));
            }

            try
            {
                var schedule = await _scheduleViewService.GetTutorScheduleAsync(tutorId, startDate, endDate);
                return Ok(ApiResponse<IEnumerable<ScheduleEntryDto>>.Ok(schedule));
            }
            catch (Exception ex)
            {
                // SỬA LỖI Ở ĐÂY: Dùng StatusCode() để set 500
                // và .Fail() chỉ với 1 tham số làm body.
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Lỗi hệ thống: {ex.Message}"));
            }
        }
        #endregion
    }
}