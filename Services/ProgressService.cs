using CookingCourseAPI;
using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Repositories;
using CookingCourseAPI.Services.Interfaces;

namespace CookingCourseAPI.Services
{
    public class ProgressService : IProgressService
    {
        private readonly IProgressRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ProgressService(IProgressRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseProgressResponse> GetCourseProgressAsync(int userId, int courseId)
        {
            var course = await _repository.GetCourseWithVideosAsync(courseId);
            if (course == null)
            {
                throw new NotFoundException("Khóa học không tồn tại.");
            }

            var progress = await _repository.GetCourseProgressAsync(userId, courseId);
            var totalCourseVideos = course.Videos?.Count ?? 0;
            var completedCourseVideoIds = GetCompletedCourseVideoIds(course, progress);
            var completedCourseVideos = completedCourseVideoIds.Count;

            return new CourseProgressResponse
            {
                CourseId = course.Id,
                CourseTitle = course.Name,
                IsCourseCompleted = totalCourseVideos > 0 && completedCourseVideos >= totalCourseVideos,
                LastUpdated = progress?.LastUpdated,
                TotalCourseVideos = totalCourseVideos,
                CompletedCourseVideos = completedCourseVideos,
                CompletedCourseVideoIds = completedCourseVideoIds
            };
        }

        public async Task<CompleteCourseVideoResponse> CompleteCourseVideoAsync(int userId, int courseId, int courseVideoId)
        {
            var course = await _repository.GetCourseWithVideosAsync(courseId);
            if (course == null)
            {
                throw new NotFoundException("Khóa học không tồn tại.");
            }

            var courseVideos = course.Videos?.ToList() ?? new List<CourseVideo>();
            if (courseVideos.Count == 0)
            {
                throw new BadRequestException("Khóa học chưa có video nào.");
            }

            var currentCourseVideo = courseVideos.FirstOrDefault(v => v.Id == courseVideoId);
            if (currentCourseVideo == null)
            {
                throw new BadRequestException("Video không thuộc khóa học này.");
            }

            var isEnrolled = await _repository.IsUserEnrolledAsync(userId, courseId);
            if (!isEnrolled)
            {
                throw new ForbiddenException("Bạn cần đăng ký khóa học trước khi cập nhật tiến độ.");
            }

            var progress = await _repository.GetCourseProgressAsync(userId, courseId);
            if (progress == null)
            {
                progress = new CourseProgress
                {
                    UserId = userId,
                    CourseId = courseId
                };
                await _repository.AddCourseProgressAsync(progress);
            }

            var alreadyCompleted = progress.CompletedCourseVideos
                .Any(cv => cv.CourseVideoId == courseVideoId);

            if (!alreadyCompleted)
            {
                progress.CompletedCourseVideos.Add(new CompletedCourseVideo
                {
                    CourseVideoId = courseVideoId
                });
            }

            var completedCourseVideoIds = GetCompletedCourseVideoIds(course, progress);
            var completedCourseVideos = completedCourseVideoIds.Count;

            progress.IsCourseCompleted = courseVideos.Count > 0 && completedCourseVideos >= courseVideos.Count;
            progress.LastUpdated = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return new CompleteCourseVideoResponse
            {
                CourseId = course.Id,
                CurrentCourseVideoId = currentCourseVideo.Id,
                CurrentCourseVideoTitle = currentCourseVideo.Title,
                IsCourseCompleted = progress.IsCourseCompleted,
                LastUpdated = progress.LastUpdated,
                TotalCourseVideos = courseVideos.Count,
                CompletedCourseVideos = completedCourseVideos,
                CompletedCourseVideoIds = completedCourseVideoIds
            };
        }

        public async Task<LearningPathProgressResponse> GetLearningPathProgressAsync(int userId, int learningPathId)
        {
            var progress = await _repository.GetLearningPathProgressAsync(userId, learningPathId);

            if (progress == null)
            {
                return new LearningPathProgressResponse
                {
                    LearningPathId = learningPathId,
                    IsPathCompleted = false,
                    LastUpdated = null
                };
            }

            return new LearningPathProgressResponse
            {
                LearningPathId = progress.LearningPathId,
                IsPathCompleted = progress.IsPathCompleted,
                LastUpdated = progress.LastUpdated
            };
        }

        private static List<int> GetCompletedCourseVideoIds(Course course, CourseProgress? progress)
        {
            if (progress?.CompletedCourseVideos == null || progress.CompletedCourseVideos.Count == 0)
            {
                return new List<int>();
            }

            var completedCourseVideoIds = progress.CompletedCourseVideos
                .Select(cv => cv.CourseVideoId)
                .ToHashSet();

            return (course.Videos ?? new List<CourseVideo>())
                .Where(v => completedCourseVideoIds.Contains(v.Id))
                .OrderBy(v => v.Position)
                .ThenBy(v => v.Id)
                .Select(v => v.Id)
                .ToList();
        }
    }
}
