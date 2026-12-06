using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Helpers;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Services.Interfaces;
using CookingCourseAPI.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CookingCourseAPI.Controllers
{
    [Route("api/blogs")]
    [ApiController]
    public class BlogsController : ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogsController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBlogs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10
        )
        {
            PagedResult<BlogResponse> blogResponses = await _blogService.GetAllBlogsAsync(page, pageSize);

            return Ok(
                ApiResponse<PagedResult<BlogResponse>>.SuccessResponse(blogResponses, "Lấy danh sách blog thành công.")
            );
        }

        [HttpGet("{blogId:int}")]
        public async Task<IActionResult> GetBlogById(int blogId)
        {
            var blogResponse = await _blogService.GetByIdAsync(blogId);

            return Ok(
                ApiResponse<BlogResponse>.SuccessResponse(blogResponse, "Lấy chi tiết blog thành công.")
            );
        }

        [HttpPost]
        [Authorize]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateBlogDto dto)
        {
            var userId = GetCurrentUserId();
            var result = await _blogService.CreateAsync(userId, dto);

            return Ok(
                ApiResponse<BlogResponse>.SuccessResponse(result, "Tạo blog thành công.")
            );
        }

        [HttpPut("{blogId:int}")]
        [Authorize]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int blogId, [FromForm] UpdateBlogDto dto)
        {
            var userId = GetCurrentUserId();
            var isAdmin = User.IsInRole(RoleConstants.Admin);
            var result = await _blogService.UpdateAsync(userId, isAdmin, blogId, dto);

            return Ok(
                ApiResponse<BlogResponse>.SuccessResponse(result, "Cập nhật blog thành công.")
            );
        }

        [HttpDelete("{blogId:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int blogId)
        {
            var userId = GetCurrentUserId();
            var isAdmin = User.IsInRole(RoleConstants.Admin);
            await _blogService.DeleteAsync(userId, isAdmin, blogId);

            return Ok(
                ApiResponse<string>.SuccessResponse(string.Empty, "Xóa blog thành công.")
            );
        }

        [HttpPost("like/{blogId}")]
        public async Task<ApiResponse<string>> LikeBlogAsync(int blogId, [FromQuery] int userId)
        {
            return await _blogService.LikeBlogAsync(blogId, userId);
        }

        [HttpGet("{blogId}/likes/count")]
        public async Task<ActionResult<ApiResponse<int>>> GetLikesCount(int blogId)
        {
            var response = await _blogService.GetLikesCountAsync(blogId);

            if (!response.Success)
            {
                return NotFound(response);
            }

            return Ok(response);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedException("Không xác định được người dùng hiện tại.");
            }

            return userId;
        }
    }
}
