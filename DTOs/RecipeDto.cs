using System.ComponentModel.DataAnnotations;

namespace CookingCourseAPI.DTOs
{
    public class RecipeDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề công thức không được để trống.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Hướng dẫn công thức không được để trống.")]
        public string Instructions { get; set; }

        public string Ingredients { get; set; }      // 🥕 Nguyên liệu  
        public string CookingTips { get; set; }      // 💡 Mẹo nấu (hoặc bạn đặt Notes/Tips gì đó)
    }
}
