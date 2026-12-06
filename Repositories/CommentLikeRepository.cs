using CookingCourseAPI.Data;
using CookingCourseAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CookingCourseAPI.Repositories
{
    public class CommentLikeRepository : GenericRepository<CommentLike>, ICommentLikeRepository
    {
        private readonly AppDbContext _context;

        public CommentLikeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsLikedAsync(int commentId, int userId, CancellationToken ct = default)
        {
            return await _context.CommentLikes
                    .AnyAsync(c => c.CommentId == commentId && c.UserId == userId, ct);
        }

        public async Task<int> CountLikesAsync(int commentId, CancellationToken ct = default)
        {
            return await _context.CommentLikes
                    .CountAsync(c => c.CommentId == commentId, ct);
        }

        public async Task<bool> AddLikeAsync(int commentId, int userId, CancellationToken ct = default)
        {
            _context.CommentLikes.Add(new CommentLike
            {
                CommentId = commentId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            });

            try
            {
                await _context.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException)
            {
                // Đã tồn tại (request song song): khóa chính (CommentId, UserId) chặn dòng trùng
                _context.ChangeTracker.Clear();   // bỏ entity lỗi khỏi tracker
                return false;
            }
        }

        public async Task<bool> RemoveLikeAsync(int commentId, int userId, CancellationToken ct = default)
        {
            // Xóa trực tiếp bằng 1 câu SQL, không cần load entity (EF Core 7+)
            var affected = await _context.CommentLikes
                .Where(l => l.CommentId == commentId && l.UserId == userId)
                .ExecuteDeleteAsync(ct);

            return affected > 0;
        }

    }
}