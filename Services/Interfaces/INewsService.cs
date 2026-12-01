using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Wrappers;

namespace CookingCourseAPI.Services
{
    public interface INewsService
    {
        Task<List<News>> GetAllNewsAsync();
        Task<News> GetNewsByIdAsync(int id);
        Task<News> CreateNewsAsync(NewsDto newsDto);
        Task<News> UpdateNewsAsync(int id, NewsDto newsDto);
        Task DeleteNewsAsync(int id);

        Task<PagedResult<NewsListItemResponse>> GetPagedNewsAsync(int page, int size);
    }
}