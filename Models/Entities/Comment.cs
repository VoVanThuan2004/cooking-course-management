using CookingCourseAPI.Models.Entities;

public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    public int BlogId { get; set; }
    public Blog Blog { get; set; }
    public bool IsDeleted { get; set; } = false;


    // Self-referencing relationship
    public int? ParentCommentId { get; set; }
    public Comment? ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();


    // Navigation đến danh sách lượt like
    public ICollection<CommentLike> Likes { get; set; } = new List<CommentLike>();

}
