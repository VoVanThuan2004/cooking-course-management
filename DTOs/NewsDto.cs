using System.ComponentModel.DataAnnotations;

namespace CookingCourseAPI.DTOs
{
    public class NewsDto
    {
        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Tiêu đề phải từ 5 đến 200 ký tự")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        [MinLength(20, ErrorMessage = "Nội dung phải có ít nhất 20 ký tự")]
        public string Content { get; set; } = null!;
    }
}