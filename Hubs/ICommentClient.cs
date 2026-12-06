using CookingCourseAPI.Models.Responses;

namespace CookingCourseAPI.Hubs
{
    public interface ICommentClient
    {
        Task CommentAdded(CommentResponse comment);
        Task CommentDeleted(int commentId, int? parentCommentId);
        Task LikeChanged(int commentId, int likeCount);
    }
}