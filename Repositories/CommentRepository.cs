using Microsoft.EntityFrameworkCore;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Repositories.Interfaces;
using CookingCourseAPI.Data;
using System.Linq.Expressions;

namespace CookingCourseAPI.Repositories
{
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        private readonly AppDbContext _context;

        public CommentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comment>> GetCommentByBlogIdAsync(Expression<Func<Comment, bool>> predicate, string[] includes = null)
        {
            IQueryable<Comment> query = _context.Comments;

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.ToListAsync();
        }

        public async Task<int> CountByBlogIdAsync(int blogId)
        {
            return await _context.Comments
                .Where(c => c.BlogId == blogId && c.ParentCommentId == null && c.IsDeleted == false)
                .CountAsync();

        }

        // public async Task<(List<Comment> Items, int TotalCount)> GetRootCommentsWithRepliesAsync(
        //     int blogId, int page, int pageSize, CancellationToken ct = default)
        // {
        //     page = Math.Max(page, 1);
        //     pageSize = Math.Clamp(pageSize, 1, 50);

        //     // Comment gốc: chưa xóa, hoặc đã xóa nhưng còn reply (để giữ cây hội thoại)
        //     var rootQuery = _context.Comments
        //             .AsNoTracking()
        //             .Where(c => c.BlogId == blogId
        //                 && c.ParentCommentId == null
        //                 && (!c.IsDeleted || c.Replies.Any(r => !r.IsDeleted))
        //             );

        //     var totalCount = await rootQuery.CountAsync();

        //     var items = await rootQuery
        //             .OrderByDescending(c => c.CreatedAt)
        //             .ThenByDescending(c => c.Id)
        //             .Skip((page - 1) * pageSize)
        //             .Take(pageSize)
        //             .Include(c => c.User)
        //             .Include(c => c.Likes)
        //             .Include(c => c.Replies.Where(r => !r.IsDeleted).OrderBy(r => r.CreatedAt))
        //                 .ThenInclude(r => r.User)
        //             .Include(c => c.Replies.Where(r => !r.IsDeleted))
        //                 .ThenInclude(r => r.Likes)
        //             .AsSplitQuery()
        //             .ToListAsync(ct);

        //     return (items, totalCount);
        // }

        public async Task<(List<Comment> Items, int TotalCount, Dictionary<int, int> ReplyCounts)>
    GetRootCommentsWithRepliesAsync(int blogId, int page, int pageSize, CancellationToken ct = default)
        {
            var rootQuery = _context.Comments
                .AsNoTracking()
                .Where(c => c.BlogId == blogId
                         && c.ParentCommentId == null
                         && (!c.IsDeleted || c.Replies.Any(r => !r.IsDeleted)));

            var totalCount = await rootQuery.CountAsync(ct);

            // Query 1: comment gốc của trang
            var items = await rootQuery
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(c => c.User)
                .Include(c => c.Likes)
                .ToListAsync(ct);

            var rootIds = items.Select(c => c.Id).ToList();

            // Query 2: reply trực tiếp (cấp 2) của các comment gốc
            var replies = await _context.Comments
                .AsNoTracking()
                .Where(r => r.ParentCommentId != null
                         && rootIds.Contains(r.ParentCommentId.Value)
                         && !r.IsDeleted)
                .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
                .Include(r => r.User)
                .Include(r => r.Likes)
                .ToListAsync(ct);

            var repliesByParent = replies.ToLookup(r => r.ParentCommentId!.Value);
            foreach (var item in items)
                item.Replies = repliesByParent[item.Id].ToList();

            // Query 3: đếm số con của TẤT CẢ comment vừa lấy (gốc + reply)
            var allIds = rootIds.Concat(replies.Select(r => r.Id)).ToList();

            var replyCounts = await _context.Comments
                .AsNoTracking()
                .Where(c => c.ParentCommentId != null
                         && allIds.Contains(c.ParentCommentId.Value)
                         && !c.IsDeleted)
                .GroupBy(c => c.ParentCommentId!.Value)
                .Select(g => new { ParentId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ParentId, x => x.Count, ct);

            return (items, totalCount, replyCounts);
        }


        public async Task<(List<Comment> Items, int TotalCount, Dictionary<int, int> ReplyCounts)>
            GetRepliesAsync(int parentId, int page, int pageSize, CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var query = _context.Comments
                .AsNoTracking()
                .Where(c => c.ParentCommentId == parentId && !c.IsDeleted);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(c => c.User)
                .Include(c => c.Likes)
                .ToListAsync(ct);

            var ids = items.Select(c => c.Id).ToList();

            // Đếm con của từng reply vừa lấy, để biết reply nào còn nút "Xem thêm"
            var replyCounts = await _context.Comments
                .AsNoTracking()
                .Where(c => c.ParentCommentId != null
                         && ids.Contains(c.ParentCommentId.Value)
                         && !c.IsDeleted)
                .GroupBy(c => c.ParentCommentId!.Value)
                .Select(g => new { ParentId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ParentId, x => x.Count, ct);

            return (items, totalCount, replyCounts);
        }


        public async Task<bool> ExistsAsync(int parentId, CancellationToken ct = default)
        {
            return await _context.Comments
                    .AnyAsync(c => c.Id == parentId, ct);
        }

    }
}