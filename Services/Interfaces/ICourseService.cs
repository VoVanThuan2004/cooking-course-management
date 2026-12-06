using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Wrappers;

namespace CookingCourseAPI.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResult<CourseResponse>> GetAllCoursesAsync(int page, int pageSize);
        Task<CourseDetailResponse> GetCourseByIdAsync(int id);
        Task<bool> AddCourseAsync(Course course);

        Task DeleteCourseAsync(int id);
        Task<CourseDetailResponse> CreateCourseWithVideosAsync(CourseCreateDto courseCreateDto);
        Task<(bool Success, string Message)> EnrollUserInCourseAsync(int userId, int courseId);
        Task<IEnumerable<Course>> GetCoursesByUserIdAsync(int userId);
        Task<IEnumerable<CourseVideo>> GetVideosByCourseIdAsync(int courseId);
        Task<bool> CheckUserEnrollmentAsync(int userId, int courseId);
        Task<CourseDetailResponse> UpdateCourseWithVideosAsync(int id, CourseCreateDto courseCreateDto);
        Task<List<VideoResponse>> GetAllVideosByCourseIdAsync(int courseId);

    }
}
