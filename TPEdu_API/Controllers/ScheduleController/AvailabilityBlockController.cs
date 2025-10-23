using BusinessLayer.DTOs.Schedule.AvailabilityBlock;
using BusinessLayer.Service.Interface.IScheduleService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BusinessLayer.Service.Interface; // Nơi chứa IAvailabilityBlockService
using BusinessLayer.DTOs.Schedule.AvailabilityBlock;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization; // Cho [Authorize]
using System.Security.Claims; // Để lấy User ID (Tutor ID)
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http; // Cho StatusCodes

namespace TPEdu_API.Controllers.ScheduleController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Tutor")] // Chỉ Tutor mới được truy cập controller này
    public class AvailabilityBlockController : ControllerBase
    {
        private readonly IAvailabilityBlockService _blockService;

        // Inject IAvailabilityBlockService
        public AvailabilityBlockController(IAvailabilityBlockService blockService)
        {
            _blockService = blockService;
        }

        // --- Endpoint để TẠO Lịch bận ---
        /// <summary>
        /// Creates a new availability block (single or recurring) for the logged-in tutor.
        /// </summary>
        /// <param name="createDto">Details of the block to create, including optional recurrence.</param>
        /// <returns>A list of created blocks or an error.</returns>
        [HttpPost("blocks")]
        [ProducesResponseType(typeof(List<AvailabilityBlockDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAvailabilityBlock([FromBody] CreateAvailabilityBlockDto createDto)
        {
            // Lấy TutorId từ thông tin đăng nhập (Claims)
            // Đảm bảo ClaimTypes.NameIdentifier chứa User ID, và User ID này liên kết đến TutorProfile ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // TODO: Bạn cần có logic để lấy TutorProfile ID từ User ID
            // Ví dụ (cần inject IGenericRepository<TutorProfile>):
            // var tutorProfile = await _tutorRepository.GetAsync(t => t.UserId == userId);
            // if (tutorProfile == null) return Unauthorized("Tutor profile not found for this user.");
            // var tutorId = tutorProfile.Id;

            // !! Giả sử userId chính là TutorProfileId cho ví dụ này !!
            var tutorId = userId;
            if (string.IsNullOrEmpty(tutorId))
            {
                return Unauthorized("Tutor ID not found in token.");
            }

            try
            {
                var createdBlocks = await _blockService.CreateBlockAsync(tutorId, createDto);

                // Trả về 201 Created cùng danh sách các block đã tạo
                // Tạo một URL giả định vì chúng ta không có endpoint GetById riêng lẻ
                var firstBlockId = createdBlocks.FirstOrDefault()?.Id ?? string.Empty;
                return CreatedAtAction(nameof(GetMyAvailabilityBlocks), new { startDate = DateTime.UtcNow.Date, endDate = DateTime.UtcNow.Date }, createdBlocks);

            }
            catch (ArgumentException ex) // Lỗi validation đầu vào (vd: EndTime < StartTime)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex) // Lỗi trùng lịch (từ service hoặc DB constraint)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex) // Các lỗi không mong muốn khác
            {
                // Nên log lỗi `ex` đầy đủ ở đây để debug
                Console.WriteLine($"ERROR Creating Block: {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred while creating the availability block." });
            }
        }

        // --- Endpoint để LẤY Lịch bận ---
        /// <summary>
        /// Gets availability blocks for the logged-in tutor within a specific date range.
        /// </summary>
        /// <param name="startDate">Start date of the range (inclusive). Format: YYYY-MM-DD</param>
        /// <param name="endDate">End date of the range (inclusive). Format: YYYY-MM-DD</param>
        /// <returns>A list of the tutor's availability blocks within the specified range.</returns>
        [HttpGet("blocks")]
        [ProducesResponseType(typeof(IEnumerable<AvailabilityBlockDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyAvailabilityBlocks([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // !! Giả sử userId chính là TutorProfileId !!
            var tutorId = userId;
            if (string.IsNullOrEmpty(tutorId))
            {
                return Unauthorized("Tutor ID not found in token.");
            }

            if (endDate < startDate)
            {
                return BadRequest(new { message = "End date must be on or after start date." });
            }

            try
            {
                var blocks = await _blockService.GetBlocksByTutorAsync(tutorId, startDate, endDate);
                return Ok(blocks);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR Getting Blocks: {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred while retrieving availability blocks." });
            }
        }

        // --- Endpoint để XÓA Lịch bận ---
        /// <summary>
        /// Deletes a specific availability block for the logged-in tutor.
        /// </summary>
        /// <param name="blockId">The ID (GUID) of the availability block to delete.</param>
        /// <returns>No content if successful, not found otherwise.</returns>
        [HttpDelete("blocks/{blockId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAvailabilityBlock(string blockId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // !! Giả sử userId chính là TutorProfileId !!
            var tutorId = userId;
            if (string.IsNullOrEmpty(tutorId))
            {
                return Unauthorized("Tutor ID not found in token.");
            }

            // Validate if blockId is a valid GUID (optional but good)
            if (!Guid.TryParse(blockId, out _))
            {
                return BadRequest(new { message = "Invalid block ID format." });
            }


            try
            {
                var success = await _blockService.DeleteBlockAsync(blockId, tutorId);

                if (success)
                {
                    return NoContent(); // HTTP 204: Thành công, không có nội dung trả về
                }
                else
                {
                    // Lý do có thể là blockId không tồn tại HOẶC block đó không thuộc về tutor này
                    return NotFound(new { message = $"Availability block with ID '{blockId}' not found or you do not have permission to delete it." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR Deleting Block {blockId}: {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred while deleting the availability block." });
            }
        }

        // --- (Tùy chọn) Endpoint để lấy chi tiết 1 block (nếu cần) ---
        // [HttpGet("blocks/{id}")]
        // public async Task<IActionResult> GetBlockById(string id) { ... }
    }
}