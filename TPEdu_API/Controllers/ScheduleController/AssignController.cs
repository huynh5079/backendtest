using BusinessLayer.DTOs.Schedule.ClassAssign; // AssignRecurringClassDto
using BusinessLayer.Service.Interface; // IStudentProfileService
using BusinessLayer.Service.Interface.IScheduleService; 
using Microsoft.AspNetCore.Mvc;
using TPEdu_API.Common.Extensions; // RequireUserId()
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using BusinessLayer.DTOs.Schedule.RecurringSchedule;
using Microsoft.AspNetCore.Authorization;

namespace TPEdu_API.Controllers.ScheduleController
{
    [Route("tpedu/v1/assigns")]
    [ApiController]
    [Authorize(Roles = "Student,Parent")] // Only allow Students and Parents
    public class AssignController : ControllerBase
    {
        private readonly IAssignService _assignService;
        private readonly IStudentProfileService _studentProfileService;

        // Constructor
        public AssignController(IAssignService assignService, IStudentProfileService studentProfileService)
        {
            _assignService = assignService;
            _studentProfileService = studentProfileService;
        }

        // --- helper for student id ---
        private async Task<string?> GetStudentIdFromClaims()
        {
            var userId = User.RequireUserId(); // Take userId from claims
            var studentProfileId = await _studentProfileService.GetStudentProfileIdByUserIdAsync(userId);
            return studentProfileId;
        }

        /// <summary>
        /// Assign student to a recurring class
        /// </summary>
        [HttpPost("recurring-class")] // Route: POST /tpedu/v1/assigns/recurring-class
        [ProducesResponseType(typeof(ClassDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignRecurringClass([FromBody] AssignRecurringClassDto assignDto)
        {
            try
            {
                var studentId = await GetStudentIdFromClaims();
                if (string.IsNullOrEmpty(studentId))
                {                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "Tài khoản chưa có hồ sơ học sinh." });
                }

                var updatedClass = await _assignService.AssignRecurringClassAsync(studentId, assignDto.ClassId);

                return Ok(updatedClass); // Return the updated ClassDto
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Fix logging 
                Console.WriteLine($"Error assigning student to class {assignDto.ClassId}: {ex.Message} --- Inner: {ex.InnerException?.Message}");
                // Fix logging end
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Đã xảy ra lỗi không mong muốn trong quá trình ghi danh." });
            }
        }
        // Other assignment endpoints cancel,... can be added here
    }
}