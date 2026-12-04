using CookingCourseAPI.DTOs;

namespace CookingCourseAPI.Services.Interfaces
{
    public interface IProgressService
    {
        Task<object> GetCourseProgressAsync(int userId, int courseId);
        Task<CourseProgressResult> UpdateCourseProgressAsync(int userId, int courseId, int courseVideoId);
        Task<object> GetLearningPathProgressAsync(string userId, int pathId);
        Task<List<int>> GetCompletedLessonIdsAsync(int userId, int courseId); // vẫn giữ tên LessonIds để không ảnh hưởng front-end
    }
}
