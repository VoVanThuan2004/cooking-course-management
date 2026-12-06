using CookingCourseAPI.Repositories;
using System.Linq.Expressions;

public interface ICommentRepository : IGenericRepository<Comment>
{
    Task<IEnumerable<Comment>> GetCommentByBlogIdAsync(Expression<Func<Comment, bool>> predicate, string[] includes = null);
    Task<int> CountByBlogIdAsync(int blogId);
    Task<(List<Comment> Items, int TotalCount, Dictionary<int, int> ReplyCounts)> GetRootCommentsWithRepliesAsync(
        int blogId, int page, int pageSize, CancellationToken ct = default);

    Task<(List<Comment> Items, int TotalCount, Dictionary<int, int> ReplyCounts)> GetRepliesAsync(int parentId, int page, int pageSize, CancellationToken ct = default);
    
    Task<bool> ExistsAsync(int parentId, CancellationToken ct = default);
}