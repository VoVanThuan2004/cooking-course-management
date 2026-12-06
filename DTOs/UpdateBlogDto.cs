namespace CookingCourseAPI.DTOs
{
    public class UpdateBlogDto
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public IFormFile? Image { get; set; }
    }
}
