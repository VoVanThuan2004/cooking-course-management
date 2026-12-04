namespace CookingCourseAPI.Models.Responses
{
    public class CourseDetailResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsFree { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<VideoResponse> Videos { get; set; } = new();
    }

    public class VideoResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public int Position { get; set; }
        public RecipeResponse? Recipe { get; set; }
    }

    public class RecipeResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Instructions { get; set; }
        public string Ingredients { get; set; }
        public string CookingTips { get; set; }
    }
}
