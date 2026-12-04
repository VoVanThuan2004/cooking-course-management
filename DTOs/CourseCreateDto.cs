using System.ComponentModel.DataAnnotations;

namespace CookingCourseAPI.DTOs
{
    public class CourseCreateDto
    {
        [Required(ErrorMessage = "Tên khóa học không được để trống.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Mô tả khóa học không được để trống.")]
        public string Description { get; set; }

        public IFormFile? Image { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá khóa học không hợp lệ.")]
        public decimal Price { get; set; }

        public bool IsFree { get; set; }

        [Required(ErrorMessage = "Danh sách video không được để trống.")]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 video.")]
        public List<VideoWithRecipesDto> Videos { get; set; }
    }
}
