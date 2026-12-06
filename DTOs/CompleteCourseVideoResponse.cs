namespace CookingCourseAPI.DTOs
{
    public class CompleteCourseVideoResponse
    {
        public int CourseId { get; set; }
        public int CurrentCourseVideoId { get; set; }
        public string CurrentCourseVideoTitle { get; set; } = string.Empty;
        public bool IsCourseCompleted { get; set; }
        public DateTime LastUpdated { get; set; }
        public int TotalCourseVideos { get; set; }
        public int CompletedCourseVideos { get; set; }
        public List<int> CompletedCourseVideoIds { get; set; } = new();
    }
}
