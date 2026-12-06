using CookingCourseAPI.DTOs;

namespace CookingCourseAPI.Services.Interfaces
{
    public interface IProgressService
    {
        Task<CourseProgressResponse> GetCourseProgressAsync(int userId, int courseId);
        Task<CompleteCourseVideoResponse> CompleteCourseVideoAsync(int userId, int courseId, int courseVideoId);
        Task<LearningPathProgressResponse> GetLearningPathProgressAsync(int userId, int learningPathId);
    }
}
