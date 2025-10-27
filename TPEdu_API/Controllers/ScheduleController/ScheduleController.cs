using BusinessLayer.DTOs.Schedule.ScheduleEntry;
using BusinessLayer.Service.Interface.IScheduleService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TPEdu_API.Controllers.ScheduleController
{
    [Route("tpedu/v1/schedules")]
    [ApiController]
    //[Authorize] // Only authenticated users can access
    [AllowAnonymous]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleViewService _scheduleViewService;

        public ScheduleController(IScheduleViewService scheduleViewService)
        {
            _scheduleViewService = scheduleViewService;
        }


        /// <param name="startDate"> (YYYY-MM-DD).</param>
        /// <param name="endDate"> (YYYY-MM-DD).</param>
        [HttpGet("tutor/{tutorId}")] // Route: GET /tpedu/v1/schedules/tutor/{tutorId}?startDate=...&endDate=...
        [ProducesResponseType(typeof(IEnumerable<ScheduleEntryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)] 
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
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
    }
}
