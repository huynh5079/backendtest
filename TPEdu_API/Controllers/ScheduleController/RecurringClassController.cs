using BusinessLayer.DTOs.Schedule.RecurringSchedule;
using BusinessLayer.Service.Interface.IScheduleService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace TPEdu_API.Controllers.ScheduleController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Tutor")] // Chỉ Gia sư được tạo lớp
    public class RecurringClassController : ControllerBase
    {
        private readonly IRecurringClassService _recurringClassService;

        public RecurringClassController(IRecurringClassService recurringClassService)
        {
            _recurringClassService = recurringClassService;
        }

        /// <summary>
        /// Tạo một lớp học mới có lịch lặp lại (chưa có học sinh).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateRecurringClass([FromBody] CreateRecurringClassDto createDto)
        {
            var tutorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(tutorId))
            {
                return Unauthorized("Không tìm thấy Tutor ID từ token.");
            }

            try
            {
                var createdClass = await _recurringClassService.CreateRecurringClassAsync(tutorId, createDto);

                // Trả về 201 Created với thông tin lớp vừa tạo
                // (Giả sử bạn sẽ có 1 endpoint GetClassById sau này)
                return CreatedAtAction(nameof(GetClassById_Placeholder), new { id = createdClass.Id }, createdClass);
            }
            catch (ArgumentException ex) // Bắt lỗi validation từ Service
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Ghi log lỗi
                Console.WriteLine($"ERROR Creating Recurring Class: {ex}");
                return StatusCode(500, new { message = "Lỗi máy chủ khi tạo lớp học." });
            }
        }

        // Endpoint tạm thời để CreatedAtAction hoạt động
        [HttpGet("{id}")]
        [AllowAnonymous] // Tạm thời
        public IActionResult GetClassById_Placeholder(string id)
        {
            return Ok(new { message = $"Endpoint GetClassById({id}) chưa được triển khai." });
        }
    }
}