using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;

namespace CookingCourseAPI.Repositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course?> GetCourseByIdAsync(int id);
        Task<IEnumerable<Course>> GetCoursesByUserIdAsync(int userId);
        Task<IEnumerable<CourseVideo>> GetVideosByCourseIdAsync(int courseId);
        Task<bool> IsUserEnrolledAsync(int userId, int courseId);
        Task<int> CountByAsync();
        Task<List<CourseResponse>>  GetPagedAsync(int page, int pageSize);
    }
}
