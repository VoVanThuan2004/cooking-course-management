using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;

namespace CookingCourseAPI.Repositories
{
    public interface INewsRepository
    {
        Task<List<News>> GetAllAsync();
        Task<News?> GetByIdAsync(int id);
        Task<News> AddAsync(News news);
        Task<News> UpdateAsync(News news);
        Task DeleteAsync(News news);
        Task<int> CountAsync();
        Task<List<NewsListItemResponse>> GetPagedAsync(int page, int size);
    }
}