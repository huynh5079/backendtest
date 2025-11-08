using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Schedule.Class;
using BusinessLayer.DTOs.Schedule.ClassSchedule;
using BusinessLayer.Service;
using BusinessLayer.Service.Interface;
using BusinessLayer.Service.Interface.IScheduleService;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.GenericType.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers
{
    [Route("tpedu/v1/classes")] 
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassController(IClassService classService)
        {
            _classService = classService;
        }

        /// <summary>
        /// [Public] Lấy danh sách các lớp học đang chờ (Pending/Active)
        /// </summary>
        [HttpGet("available")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAvailableClasses()
        {
            var classes = await _classService.GetAvailableClassesAsync();
            return Ok(ApiResponse<IEnumerable<ClassDto>>.Ok(classes));
        }

        /// <summary>
        /// [Public] Lấy chi tiết một lớp học
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetClassById(string id)
        {
            var classDetail = await _classService.GetClassByIdAsync(id);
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
            var classes = await _classService.GetMyClassesAsync(tutorUserId);
            return Ok(ApiResponse<IEnumerable<ClassDto>>.Ok(classes));
        }

        /// <summary>
        /// [Tutor] Cập nhật thông tin lớp học (khi còn Pending)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> UpdateClass(string id, [FromBody] UpdateClassDto dto)
        {
            var tutorUserId = User.RequireUserId();
            var updatedClass = await _classService.UpdateClassAsync(tutorUserId, id, dto);
            return Ok(ApiResponse<ClassDto>.Ok(updatedClass));
        }

        /// <summary>
        /// [Tutor] Xóa một lớp học (khi còn Pending)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> DeleteClass(string id)
        {
            var tutorUserId = User.RequireUserId();
            await _classService.DeleteClassAsync(tutorUserId, id);
            return Ok(ApiResponse<object>.Ok(null, "Xóa lớp học thành công."));
        }
    }
}
