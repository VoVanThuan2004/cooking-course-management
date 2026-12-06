using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CookingCourseAPI.Controllers
{
    [ApiController]
    [Route("api/progress")]
    [Authorize]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressService _progressService;

        public ProgressController(IProgressService progressService)
        {
            _progressService = progressService;
        }

        [HttpPost("courses/{courseId:int}/course-videos/{courseVideoId:int}/complete")]
        public async Task<IActionResult> CompleteCourseVideo(int courseId, int courseVideoId)
        {
            var userId = GetCurrentUserId();
            var result = await _progressService.CompleteCourseVideoAsync(userId, courseId, courseVideoId);

            return Ok(
                ApiResponse<CompleteCourseVideoResponse>.SuccessResponse(
                    result,
                    "Cập nhật tiến độ thành công."
                )
            );
        }

        [HttpGet("courses/{courseId:int}")]
        public async Task<IActionResult> GetCourseProgress(int courseId)
        {
            var userId = GetCurrentUserId();
            var result = await _progressService.GetCourseProgressAsync(userId, courseId);

            return Ok(
                ApiResponse<CourseProgressResponse>.SuccessResponse(
                    result,
                    "Lấy tiến độ khóa học thành công."
                )
            );
        }

        [HttpGet("learning-paths/{learningPathId:int}")]
        public async Task<IActionResult> GetLearningPathProgress(int learningPathId)
        {
            var userId = GetCurrentUserId();
            var result = await _progressService.GetLearningPathProgressAsync(userId, learningPathId);

            return Ok(
                ApiResponse<LearningPathProgressResponse>.SuccessResponse(
                    result,
                    "Lấy tiến độ lộ trình học thành công."
                )
            );
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedException("Không tìm thấy thông tin người dùng trong token.");
            }

            return userId;
        }
    }
}
