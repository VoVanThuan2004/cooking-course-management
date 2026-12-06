using CookingCourseAPI.Data;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using Microsoft.EntityFrameworkCore;

namespace CookingCourseAPI.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly AppDbContext _context;

        public NewsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<News>> GetAllAsync()
        {
            return await _context.News.OrderByDescending(n => n.CreatedAt).ToListAsync();
        }

        public async Task<News?> GetByIdAsync(int id)
        {
            return await _context.News.FindAsync(id);
        }

        public async Task<News> AddAsync(News news)
        {
            _context.News.Add(news);
            await _context.SaveChangesAsync();
            return news;
        }

        public async Task<News> UpdateAsync(News news)
        {
            _context.News.Update(news);
            await _context.SaveChangesAsync();
            return news;
        }

        public async Task DeleteAsync(News news)
        {
            _context.News.Remove(news);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.News.CountAsync();
        }

        public async Task<List<News>> GetPagedAsync(int page, int size)
        {
            return await _context.News
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            // .Select(n => new NewsListItemResponse
            // {
            //     Id = n.Id,
            //     Title = n.Title,
            //     // Cắt 200 ký tự ngay trong SQL, không kéo cả Content về
            //     Excerpt = n.Content.Length > 200
            //     ? n.Content.Substring(0, 200) + "..."
            //     : n.Content,
            //     CreatedAt = n.CreatedAt
            // })
            .ToListAsync();
        }
    }
}