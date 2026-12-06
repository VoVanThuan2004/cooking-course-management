namespace CookingCourseAPI.Models.Responses
{
    public class CommentLikeResponse
    {
        public int CommentId { get; set; }
        public bool IsLiked { get; set; }
        public int LikeCount { get; set; }
    }
}