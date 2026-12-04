namespace CookingCourseAPI.Models.Entities
{
    public class CourseVideo
    {
        public int Id { get; set; }
        public string Title { get; set; }          // Tên video
        public string Url { get; set; }            // Link video
        public int Position { get; set; }          // Vị trí hiển thị video trong khóa học
        public int CourseId { get; set; }          // FK tới Course
        public Course Course { get; set; }
        public Recipe Recipe { get; set; }

        // Reference navigation
        public List<CompletedCourseVideo> CompletedCourseVideos { get; set; } = new();
    }
}
