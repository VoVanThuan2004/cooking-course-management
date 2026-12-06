using CookingCourseAPI.Models.Entities;

namespace CookingCourseAPI.Repositories
{
    public interface ICommentLikeRepository : IGenericRepository<CommentLike>
    {
        Task<bool> IsLikedAsync(int commentId, int userId, CancellationToken ct = default);
        Task<int> CountLikesAsync(int commentId, CancellationToken ct = default);
        Task<bool> AddLikeAsync(int commentId, int userId, CancellationToken ct = default);
        Task<bool> RemoveLikeAsync(int commentId, int userId, CancellationToken ct = default);
    }
}