using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.VideoAnalysis;
using BusinessLayer.Service.Interface;
using DataLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TPEdu_API.Common.Extensions;

namespace TPEdu_API.Controllers
{
    [ApiController]
    [Route("tpedu/v1/lessons/{lessonId}/materials/{mediaId}/analysis")]
    [Authorize]
    public class VideoAnalysisController : ControllerBase
    {
        private readonly IVideoAnalysisService _videoAnalysisService;
        private readonly DataLayer.Repositories.Abstraction.IUnitOfWork _uow;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<VideoAnalysisController> _logger;

        public VideoAnalysisController(
            IVideoAnalysisService videoAnalysisService,
            DataLayer.Repositories.Abstraction.IUnitOfWork uow,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<VideoAnalysisController> logger)
        {
            _videoAnalysisService = videoAnalysisService;
            _uow = uow;
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        /// <summary>
        /// Lấy kết quả phân tích video (chỉ học sinh và phụ huynh)
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Student,Parent")]
        public async Task<IActionResult> GetAnalysis(string lessonId, string mediaId)
        {
            // Kiểm tra quyền truy cập
            var userId = User.RequireUserId();
            await CheckAccessPermissionAsync(userId, lessonId);

            var analysis = await _videoAnalysisService.GetAnalysisAsync(mediaId);
            if (analysis == null)
                return NotFound(ApiResponse<object>.Fail("Chưa có kết quả phân tích cho video này."));

            return Ok(ApiResponse<object>.Ok(analysis, "Lấy kết quả phân tích thành công"));
        }

        /// <summary>
        /// Trigger phân tích video (hoặc phân tích lại) - Chỉ học sinh và phụ huynh
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Student,Parent")]
        public async Task<IActionResult> AnalyzeVideo(string lessonId, string mediaId, CancellationToken ct)
        {
            var userId = User.RequireUserId();
            await CheckAccessPermissionAsync(userId, lessonId);

            // Lấy media info
            var media = await _uow.Media.GetByIdAsync(mediaId);
            if (media == null || media.LessonId != lessonId)
                return NotFound(ApiResponse<object>.Fail("Không tìm thấy video."));

            if (string.IsNullOrEmpty(media.FileUrl))
                return BadRequest(ApiResponse<object>.Fail("Video không có URL hợp lệ."));

            try
            {
                // Tạo hoặc update analysis record với status Processing trước
                var existing = await _uow.VideoAnalyses.GetByMediaIdAsync(mediaId);
                VideoAnalysis analysis;
                
                if (existing != null)
                {
                    analysis = existing;
                    analysis.Status = VideoAnalysisStatus.Processing;
                    analysis.UpdatedAt = DateTime.Now;
                    await _uow.VideoAnalyses.UpdateAsync(analysis);
                }
                else
                {
                    analysis = new VideoAnalysis
                    {
                        MediaId = mediaId,
                        LessonId = lessonId,
                        Status = VideoAnalysisStatus.Processing
                    };
                    await _uow.VideoAnalyses.CreateAsync(analysis);
                }
                await _uow.SaveChangesAsync();

                // Chạy phân tích trong background để không block response
                // Sử dụng IServiceScopeFactory để tạo scope mới cho background task
                _logger.LogInformation($"Bắt đầu phân tích video: MediaId={mediaId}, LessonId={lessonId}, VideoUrl={media.FileUrl}");
                
                _ = Task.Run(async () =>
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var videoAnalysisService = scope.ServiceProvider.GetRequiredService<IVideoAnalysisService>();
                    var uow = scope.ServiceProvider.GetRequiredService<DataLayer.Repositories.Abstraction.IUnitOfWork>();
                    var logger = scope.ServiceProvider.GetRequiredService<ILogger<VideoAnalysisController>>();
                    
                    try
                    {
                        logger.LogInformation($"Background task: Bắt đầu phân tích video {mediaId}");
                        var result = await videoAnalysisService.AnalyzeVideoAsync(mediaId, lessonId, media.FileUrl, ct);
                        logger.LogInformation($"Background task: Phân tích video {mediaId} thành công. Status={result.Status}");
                    }
                    catch (Exception ex)
                    {
                        // Log error chi tiết
                        logger.LogError(ex, $"Background task: Lỗi khi phân tích video {mediaId}: {ex.Message}");
                        logger.LogError($"Stack trace: {ex.StackTrace}");
                        
                        try
                        {
                            var failedAnalysis = await uow.VideoAnalyses.GetByMediaIdAsync(mediaId);
                            if (failedAnalysis != null)
                            {
                                failedAnalysis.Status = VideoAnalysisStatus.Failed;
                                failedAnalysis.ErrorMessage = $"{ex.Message}\n\nStack: {ex.StackTrace}";
                                failedAnalysis.UpdatedAt = DateTime.Now;
                                await uow.VideoAnalyses.UpdateAsync(failedAnalysis);
                                await uow.SaveChangesAsync();
                                logger.LogInformation($"Background task: Đã cập nhật status Failed cho video {mediaId}");
                            }
                        }
                        catch (Exception dbEx)
                        {
                            logger.LogError(dbEx, $"Background task: Lỗi khi cập nhật failed status: {dbEx.Message}");
                        }
                    }
                }, ct);

                // Trả về ngay với status Processing
                var resultDto = new VideoAnalysisDto
                {
                    Id = analysis.Id,
                    MediaId = analysis.MediaId,
                    LessonId = analysis.LessonId,
                    Status = analysis.Status.ToString(),
                    CreatedAt = analysis.CreatedAt,
                    UpdatedAt = analysis.UpdatedAt
                };
                
                return Ok(ApiResponse<object>.Ok(resultDto, "Đã bắt đầu phân tích video. Vui lòng chờ..."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail($"Lỗi khi phân tích video: {ex.Message}"));
            }
        }

        /// <summary>
        /// Hỏi câu hỏi về video (chỉ học sinh và phụ huynh)
        /// </summary>
        [HttpPost("ask")]
        [Authorize(Roles = "Student,Parent")]
        public async Task<IActionResult> AskQuestion(
            string lessonId,
            string mediaId,
            [FromBody] VideoQuestionRequestDto request,
            CancellationToken ct)
        {
            // Kiểm tra quyền truy cập
            var userId = User.RequireUserId();
            await CheckAccessPermissionAsync(userId, lessonId);

            if (string.IsNullOrWhiteSpace(request.Question))
                return BadRequest(ApiResponse<object>.Fail("Câu hỏi không được để trống."));

            try
            {
                var response = await _videoAnalysisService.AnswerQuestionAsync(mediaId, request, ct);
                return Ok(ApiResponse<object>.Ok(response, "Trả lời câu hỏi thành công"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail($"Lỗi khi trả lời câu hỏi: {ex.Message}"));
            }
        }

        #region Helper Methods

        private async Task CheckAccessPermissionAsync(string userId, string lessonId)
        {
            var (lesson, cls) = await _uow.Lessons.GetWithClassAsync(lessonId);

            // Chỉ học sinh và phụ huynh được truy cập
            var studentProfileId = await _uow.StudentProfiles.GetIdByUserIdAsync(userId);
            
            if (studentProfileId != null)
            {
                // Kiểm tra quyền Student
                var isApproved = await _uow.ClassAssigns.IsApprovedAsync(cls.Id, studentProfileId);
                if (!isApproved)
                    throw new UnauthorizedAccessException("Bạn không có quyền truy cập.");
            }
            else
            {
                // Kiểm tra quyền Parent (xem con)
                var parentProfile = await _uow.ParentProfiles.GetByUserIdAsync(userId);
                if (parentProfile == null)
                    throw new UnauthorizedAccessException("Chỉ học sinh và phụ huynh mới có quyền phân tích video bài giảng.");

                // Kiểm tra parent có con trong lớp này không
                var children = await _uow.ParentProfiles.GetChildrenAllAsync(userId);
                var hasChildInClass = false;
                
                foreach (var (link, stu, childUser) in children)
                {
                    var isApproved = await _uow.ClassAssigns.IsApprovedAsync(cls.Id, stu.Id);
                    if (isApproved)
                    {
                        hasChildInClass = true;
                        break;
                    }
                }

                if (!hasChildInClass)
                    throw new UnauthorizedAccessException("Bạn không có quyền truy cập. Con của bạn không tham gia lớp học này.");
            }
        }

        #endregion
    }
}

