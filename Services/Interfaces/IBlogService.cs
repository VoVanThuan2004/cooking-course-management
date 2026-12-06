using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Wrappers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CookingCourseAPI.Services.Interfaces
{
    public interface IBlogService
    {
        Task<PagedResult<BlogResponse>> GetAllBlogsAsync(int page, int pageSize);
        Task<BlogResponse> GetByIdAsync(int id);
        Task<BlogResponse> CreateAsync(int userId, CreateBlogDto dto);
        Task<BlogResponse> UpdateAsync(int userId, bool isAdmin, int blogId, UpdateBlogDto dto);
        Task DeleteAsync(int userId, bool isAdmin, int blogId);
        Task<ApiResponse<IEnumerable<Blog>>> GetBlogsByUserIdAsync(int userId);
        Task<ApiResponse<IEnumerable<Blog>>> SearchBlogsAsync(string keyword);
        Task<ApiResponse<string>> LikeBlogAsync(int blogId, int userId);
        Task<ApiResponse<int>> GetLikesCountAsync(int blogId);
    }
}
