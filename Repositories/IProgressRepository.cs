using CookingCourseAPI.Models.Entities;

namespace CookingCourseAPI.Repositories
{
    public interface IProgressRepository
    {
        Task<CourseProgress?> GetCourseProgressAsync(int userId, int courseId);
        Task<Course?> GetCourseWithVideosAsync(int courseId);
        Task<bool> IsUserEnrolledAsync(int userId, int courseId);
        Task<LearningPathProgress?> GetLearningPathProgressAsync(int userId, int learningPathId);
        Task AddCourseProgressAsync(CourseProgress progress);
    }
}
