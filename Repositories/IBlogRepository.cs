using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;

namespace CookingCourseAPI.Repositories.Interfaces
{
    public interface IBlogRepository : IGenericRepository<Blog>
    {
        Task<IEnumerable<Blog>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Blog>> SearchAsync(string keyword);
        Task<List<BlogResponse>> GetPagedAsync(int pageNumber, int pageSize);
        Task<int> CountAsync();
        Task<bool> ExistsAsync(int blogId, CancellationToken cancellationToken = default);
    }
}