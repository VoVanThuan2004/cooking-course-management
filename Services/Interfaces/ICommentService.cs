using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Wrappers;

namespace CookingCourseAPI.Services.Interfaces
{
    public interface ICommentService
    {
        Task<CommentResponse> AddCommentAsync(int userId, CreateCommentDto dto);
        Task<CommentLikeResponse> ToggleLikeAsync(int userId, int commentId);
        Task<PagedResult<CommentResponse>> GetCommentsByBlogIdAsync(int blogId, int? currentUserId, int page, int pageSize);
        Task<PagedResult<CommentResponse>> GetRepliesAsync(int parentId, int? currentUserId, int page, int pageSize);
        Task<ApiResponse<string>> ReportCommentAsync(CreateCommentReportDto dto);
    }
}
