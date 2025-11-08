using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Schedule.ClassSchedule;
using BusinessLayer.Service.Interface;
using BusinessLayer.Service.Interface.IScheduleService;
using BusinessLayer.Service.ScheduleService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers.ScheduleController
{
    [Route("tpedu/v1/recurring-class")]
    [ApiController]
    [Authorize(Roles = "Tutor")]
    public class RecurringClassController : ControllerBase
    {
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITutorProfileService _tutorProfileService;

        public RecurringClassController(
                    IClassScheduleService classScheduleService,
                    ITutorProfileService tutorProfileService)
        {
            _classScheduleService = classScheduleService;
            _tutorProfileService = tutorProfileService;
        }

        private async Task<string?> GetTutorIdFromClaims()
        {
            var userId = User.RequireUserId(); // Take UserId from claim "uid"
            var tutorProfileId = await _tutorProfileService.GetTutorProfileIdByUserIdAsync(userId);
            return tutorProfileId;
        }

        /// <summary>
        /// Create a class wwith recurring schedule (no assign).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateRecurringClass([FromBody] CreateClassScheduleDto createDto)
        {
                var userId = User.RequireUserId();
                var tutorProfileId = await _tutorProfileService.GetTutorProfileIdByUserIdAsync(userId);
                
                if (string.IsNullOrEmpty(tutorProfileId))
                {
                    // User role Tutor but no profile -> 403 Forbidden
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "Người dùng chưua được cấp phép làm gia sư." });
                }

                // Call with corect TutorProfile.Id
                var createdClass = await _classScheduleService.CreateRecurringClassScheduleAsync(tutorProfileId, createDto);

                return CreatedAtAction(
                    nameof(GetClassById_Placeholder), 
                    new { id = createdClass.Id },
                    ApiResponse<ClassDto>.Ok(createdClass));
        }

        // Temporary endpoint
        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetClassById_Placeholder(string id)
        {
            return Ok(new { message = $"Endpoint GetClassById({id}) chưa được triển khai." });
        }
    }
}