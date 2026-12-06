using CookingCourseAPI.Data;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CookingCourseAPI.Repositories
{
    public class BlogRepository : GenericRepository<Blog>, IBlogRepository
    {
        public BlogRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Blog>> GetByUserIdAsync(int userId)
        {
            return await _context.Blogs
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Blog>> SearchAsync(string keyword)
        {
            return await _context.Blogs
                .Where(b => b.Title.Contains(keyword) || b.Content.Contains(keyword))
                .ToListAsync();
        }

        public async Task<List<BlogResponse>> GetPagedAsync(int pageNumber, int pageSize)
        {
            return await _context.Blogs
                .OrderByDescending(b => b.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BlogResponse
                {
                    Id = b.Id,
                    Title = b.Title,
                    Content = b.Content,
                    ImageUrl = b.ImageUrl,
                    UserId = b.UserId,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.Blogs.CountAsync();
        }

        public async Task<bool> ExistsAsync(int blogId, CancellationToken token = default)
        {
            return await _context.Blogs
                .AnyAsync(b => b.Id == blogId, token);
        }

    }
}