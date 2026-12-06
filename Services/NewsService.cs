using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Repositories;
using CookingCourseAPI.Wrappers;

namespace CookingCourseAPI.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _repository;

        public NewsService(INewsRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<News>> GetAllNewsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<News> GetNewsByIdAsync(int id)
        {
            var newDetail = await GetNewsById(id);

            return newDetail;
        }

        public async Task<News> CreateNewsAsync(NewsDto newsDto)
        {
            var news = new News
            {
                Title = newsDto.Title.Trim(),
                Content = newsDto.Content.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.AddAsync(news);
        }

        public async Task<News> UpdateNewsAsync(int id, NewsDto newsDto)
        {
            var newsCurrent = await GetNewsById(id);

            newsCurrent.Title = newsDto.Title.Trim();
            newsCurrent.Content = newsDto.Content.Trim();

            return await _repository.UpdateAsync(newsCurrent);
        }

        public async Task DeleteNewsAsync(int id)
        {
            var news = await GetNewsById(id);

            await _repository.DeleteAsync(news);
        }

        public async Task<PagedResult<NewsListItemResponse>> GetPagedNewsAsync(int page, int size)
        {
            var total = await _repository.CountAsync();
            var news = await _repository.GetPagedAsync(page, size);

            return new PagedResult<NewsListItemResponse>(
                news.Select(n => MapToNewsResponse(n)).ToList(), 
                total, 
                page, 
                size
            );
        }

        public async Task<News> GetNewsById(int id)
        {
            var newDetail = await _repository.GetByIdAsync(id);
            if (newDetail == null)
            {
                throw new NotFoundException("Tin tức không tồn tại");
            }
            return newDetail;
        }

        private NewsListItemResponse MapToNewsResponse(News n)
        {
            return new NewsListItemResponse
            {
                Id = n.Id,
                Title = n.Title,
                // Cắt 200 ký tự ngay trong SQL, không kéo cả Content về
                Excerpt = n.Content.Length > 200
                    ? n.Content.Substring(0, 200) + "..."
                    : n.Content,
                CreatedAt = n.CreatedAt
            };
        }
    }
}