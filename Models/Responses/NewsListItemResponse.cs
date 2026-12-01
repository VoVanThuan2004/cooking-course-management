namespace CookingCourseAPI.Models.Responses
{
    public class NewsListItemResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Excerpt { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}