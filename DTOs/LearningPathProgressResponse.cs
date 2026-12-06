namespace CookingCourseAPI.DTOs
{
    public class LearningPathProgressResponse
    {
        public int LearningPathId { get; set; }
        public bool IsPathCompleted { get; set; }
        public DateTime? LastUpdated { get; set; }
    }
}
