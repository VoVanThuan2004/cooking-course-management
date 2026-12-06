using System.ComponentModel.DataAnnotations;

namespace CookingCourseAPI.DTOs
{
    public class CreateCommentDto
    {
        [Required]
        public int BlogId { get; set; }

        public int? ParentCommentId { get; set; }

        [Required]
        public string Content { get; set; }
    }

}
