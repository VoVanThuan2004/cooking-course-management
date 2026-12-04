namespace CookingCourseAPI.Models.Entities
{
    public class CourseProgress
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public bool IsCourseCompleted { get; set; }
        public DateTime LastUpdated { get; set; }
        public List<CompletedCourseVideo> CompletedCourseVideos { get; set; } = new();
    }
}