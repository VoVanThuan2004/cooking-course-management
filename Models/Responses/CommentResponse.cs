namespace CookingCourseAPI.Models.Responses
{
    public class CommentResponse
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int BlogId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Boolean IsDeleted { get; set; }

        // Thông tin người bình luận
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserAvatar { get; set; }

        // Thông tin tương tác
        public int LikeCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }

        // Thông tin trả lời
        public int? ParentCommentId { get; set; }
        public int ReplyCount { get; set; }
        public List<CommentResponse> Replies { get; set; } = new();
    }
}