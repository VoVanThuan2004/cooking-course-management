using CookingCourseAPI.Data;
using CookingCourseAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CookingCourseAPI.Repositories
{
    public class ProgressRepository : IProgressRepository
    {
        private readonly AppDbContext _context;

        public ProgressRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CourseProgress?> GetCourseProgressAsync(int userId, int courseId)
        {
            return await _context.CourseProgresses
                .Include(p => p.CompletedCourseVideos)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.CourseId == courseId);
        }

        public async Task<Course?> GetCourseWithVideosAsync(int courseId)
        {
            return await _context.Courses
                .Include(c => c.Videos)
                .FirstOrDefaultAsync(c => c.Id == courseId);
        }

        public async Task<bool> IsUserEnrolledAsync(int userId, int courseId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);
        }

        public async Task<LearningPathProgress?> GetLearningPathProgressAsync(int userId, int learningPathId)
        {
            var userIdValue = userId.ToString();

            return await _context.LearningPathProgresses
                .FirstOrDefaultAsync(p =>
                    p.UserId == userIdValue &&
                    p.LearningPathId == learningPathId);
        }

        public async Task AddCourseProgressAsync(CourseProgress progress)
        {
            await _context.CourseProgresses.AddAsync(progress);
        }
    }
}
