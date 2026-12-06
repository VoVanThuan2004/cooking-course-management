using Microsoft.AspNetCore.Mvc;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Services.Interfaces;
using CookingCourseAPI.DTOs;
using CookingCourseAPI.Services;
using CookingCourseAPI.Wrappers;
using Microsoft.AspNetCore.Authorization;
using CookingCourseAPI.Helpers;

namespace CookingCourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ICourseVideoService _courseVideoService;

        public CoursesController(ICourseService courseService, ICourseVideoService courseVideoService)
        {
            _courseService = courseService;
            _courseVideoService = courseVideoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10
        )
        {
            PagedResult<CourseResponse> courses = await _courseService.GetAllCoursesAsync(page, pageSize);

            return Ok(
                ApiResponse<PagedResult<CourseResponse>>.SuccessResponse(courses, "Lấy danh sách khóa học thành công")
            );
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var courseDetail = await _courseService.GetCourseByIdAsync(id);

            return Ok(ApiResponse<CourseDetailResponse>.SuccessResponse(courseDetail, "Lấy chi tiết khóa học thành công"));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            await _courseService.DeleteCourseAsync(id);

            return Ok(ApiResponse<string>.SuccessResponse("Course deleted successfully"));
        }

        // API tạo khóa học và nhiều video
        [HttpPost]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> CreateCourseWithVideos([FromForm] CourseCreateDto courseCreateDto)
        {
            var createdCourse = await _courseService.CreateCourseWithVideosAsync(courseCreateDto);

            return Ok(
                ApiResponse<CourseDetailResponse>.SuccessResponse(createdCourse, "Tạo khóa học thành công")
            );
        }


        [HttpPost("enroll")]
        public async Task<IActionResult> Enroll([FromBody] CourseEnrollDto enrollDto)
        {
            var result = await _courseService.EnrollUserInCourseAsync(enrollDto.UserId, enrollDto.CourseId);

            if (!result.Success)
            {
                return BadRequest(ApiResponse<string>.FailResponse(result.Message));
            }

            return Ok(ApiResponse<string>.SuccessResponse(result.Message));
        }

        [HttpGet("{id}/videos")]
        public async Task<IActionResult> GetVideosByCourseId(int id)
        {
            var videos = await _courseService.GetAllVideosByCourseIdAsync(id);

            return Ok(
                ApiResponse<List<VideoResponse>>.SuccessResponse(videos, "Lấy danh sách videos từ khóa học thành công")
            );
        }

        [HttpGet("{videoId}/recipes")]
        public async Task<ActionResult<RecipeResponse>> GetRecipesByVideoId(int videoId)
        {
            var recipes = await _courseVideoService.GetRecipesByVideoIdAsync(videoId);


            return Ok(
                ApiResponse<RecipeResponse>.SuccessResponse(recipes, "Lấy công thức nấu ăn của video")

            );
        }

        [HttpGet("{videoId}/with-recipes")]
        public async Task<ActionResult<VideoResponse>> GetVideoWithRecipes(int videoId)
        {
            var videoResponse = await _courseVideoService.GetVideoWithRecipesDtoByIdAsync(videoId);

            return Ok(
                ApiResponse<VideoResponse>.SuccessResponse(videoResponse, "Lấy video cùng với công thức nấu ăn")
            );
        }

        [HttpGet("check-enrollment")]
        public async Task<IActionResult> CheckEnrollment([FromQuery] int userId, [FromQuery] int courseId)
        {
            var isEnrolled = await _courseService.CheckUserEnrollmentAsync(userId, courseId);
            return Ok(
                ApiResponse<object>.SuccessResponse(isEnrolled, "Kiểm tra người dùng đã đăng ký khóa học")
            );
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCourseWithVideos(int id, [FromForm] CourseCreateDto courseCreateDto)
        {
            var updatedCourse = await _courseService.UpdateCourseWithVideosAsync(id, courseCreateDto);

            return Ok(
                ApiResponse<CourseDetailResponse>.SuccessResponse(updatedCourse, "Cập nhật khóa học thành công")
            );
        }

    }
}