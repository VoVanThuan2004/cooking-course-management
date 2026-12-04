using System.ComponentModel.DataAnnotations;

namespace CookingCourseAPI.DTOs
{
    public class VideoWithRecipesDto
    {
        [Required(ErrorMessage = "Tiêu đề video không được để trống.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "URL video không được để trống.")]
        public string Url { get; set; }

        public RecipeDto? Recipe { get; set; }
    }
}
