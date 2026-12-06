using System.ComponentModel.DataAnnotations;

namespace CookingCourseAPI.DTOs
{
    public class CreateBlogDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
    }
}
