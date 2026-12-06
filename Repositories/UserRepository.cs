using CookingCourseAPI.Data;
using CookingCourseAPI.Helpers;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using Microsoft.EntityFrameworkCore;
namespace CookingCourseAPI.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
        public async Task<User?> FindByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<User?> FindByIdAsync(int userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<List<UserResponse>> GetPagedAsync(int page, int size)
        {
            return await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .Where(u => u.Role == RoleConstants.User)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(u => new UserResponse
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
                AvatarUrl = u.AvatarUrl,
                Bio = u.Bio,
                IsLocked = u.IsLocked
            })
            .ToListAsync();
        }

        public async Task<int> CountByAsync()
        {
            return await _context.Users.CountAsync(u => u.Role == RoleConstants.User);
        }
    }

}
