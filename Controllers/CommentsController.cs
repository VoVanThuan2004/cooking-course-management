using System.Security.Claims;
using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Services.Interfaces;
using CookingCourseAPI.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookingCourseAPI.Controllers
{
    [ApiController]
    [Route("api/comments")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;


        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // GET: api/comments/5/blog
        [HttpGet("{blogId}/blog")]
        public async Task<IActionResult> GetCommentsByBlogId(int blogId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var userId = GetCurrentUserId();
            var result = await _commentService.GetCommentsByBlogIdAsync(blogId, userId, page, pageSize);

            return Ok(
                ApiResponse<PagedResult<CommentResponse>>.SuccessResponse(result, "Lấy danh sách bình luận trong bài blog")
            );
        }

        [HttpGet("{parentId}/replies")]
        public async Task<ActionResult<PagedResult<CommentResponse>>> GetReplies(
            int parentId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var userId = User.Identity?.IsAuthenticated == true ? GetCurrentUserId() : (int?)null;
            var result = await _commentService.GetRepliesAsync(parentId, userId, page, pageSize);

            return Ok(
                ApiResponse<PagedResult<CommentResponse>>.SuccessResponse(result, "Lấy danh sách bình luận trả lời")
            );
        }


        // POST: api/comments
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostComment([FromBody] CreateCommentDto dto)
        {
            var userId = GetCurrentUserId();
            var commentResponse = await _commentService.AddCommentAsync(userId, dto);
            return Ok(
                ApiResponse<CommentResponse>.SuccessResponse(commentResponse, "Thêm bình luận mới thành công")
            );
        }

        // POST: api/comments/{commentId}/like
        [HttpPost("{commentId}/like")]
        [Authorize]
        public async Task<IActionResult> ToggleLike(int commentId)
        {
            var userId = GetCurrentUserId();
            var commentLikeResponse = await _commentService.ToggleLikeAsync(userId, commentId);
            var message = commentLikeResponse.IsLiked ? "Đã like comment" : "Đã unlike comment";

            return Ok(
                ApiResponse<CommentLikeResponse>.SuccessResponse(commentLikeResponse, message)
            );
        }

        // POST: api/comments/report
        [HttpPost("report")]
        public async Task<IActionResult> ReportComment([FromBody] CreateCommentReportDto dto)
        {
            var response = await _commentService.ReportCommentAsync(dto);
            return StatusCode(response.Success ? 200 : 400, response);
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
