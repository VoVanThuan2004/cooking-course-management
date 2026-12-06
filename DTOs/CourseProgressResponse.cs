namespace CookingCourseAPI.DTOs
{
    public class CourseProgressResponse
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public bool IsCourseCompleted { get; set; }
        public DateTime? LastUpdated { get; set; }
        public int TotalCourseVideos { get; set; }
        public int CompletedCourseVideos { get; set; }
        public List<int> CompletedCourseVideoIds { get; set; } = new();
    }
}
