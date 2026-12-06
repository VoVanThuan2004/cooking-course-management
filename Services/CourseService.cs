using CloudinaryDotNet.Actions;
using CloudinaryDotNet;
using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Repositories;
using CookingCourseAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using CookingCourseAPI.Services;
using CookingCourseAPI.Models.Responses;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using CookingCourseAPI.Wrappers;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseVideoRepository _courseVideoRepository;
    private readonly IGenericRepository<Enrollment> _enrollCourseRepository;
    private readonly IGenericRepository<Recipe> _recipeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly PhotoService photo;


    public CourseService(
        ICourseRepository courseRepository,
        ICourseVideoRepository courseVideoRepository,
        IGenericRepository<Enrollment> enrollCourseRepository,
        IGenericRepository<Recipe> recipeRepository, IUnitOfWork unitOfWork, PhotoService photoService)
    {
        _courseRepository = courseRepository;
        _courseVideoRepository = courseVideoRepository;
        _enrollCourseRepository = enrollCourseRepository;
        _recipeRepository = recipeRepository;
        _unitOfWork = unitOfWork;
        photo = photoService;
    }

    public async Task<PagedResult<CourseResponse>> GetAllCoursesAsync(int page, int pageSize)
    {
        var total = await _courseRepository.CountByAsync();

        var courses = await _courseRepository.GetPagedAsync(page, pageSize);

        return new PagedResult<CourseResponse>(
            courses.Select(c => MapToCourseResponse(c)).ToList(), 
            total, 
            page, 
            pageSize
        );
    }

    public async Task<CourseDetailResponse> GetCourseByIdAsync(int id)
    {
        var course = await _courseRepository.GetCourseDetailByIdAsync(id);
        if (course == null)
        {
            throw new NotFoundException("Khóa học không tồn tại");
        }

        var videos = (course.Videos ?? Enumerable.Empty<CourseVideo>())
            .OrderBy(v => v.Position)
            .ThenBy(v => v.Id)
            .Select(v => MapVideoResponse(v, v.Recipe))
            .ToList();

        return MapCourseDetailResponse(course, videos);
    }

    public async Task<bool> AddCourseAsync(Course course)
    {
        await _courseRepository.AddAsync(course);

        if (course.Videos != null && course.Videos.Any())
        {
            var position = 1;
            foreach (var video in course.Videos)
            {
                video.CourseId = course.Id;
                video.Position = position++;
                await _courseVideoRepository.AddAsync(video);
            }
        }

        return await _courseRepository.SaveChangesAsync();
    }

    public async Task DeleteCourseAsync(int id)
    {
        var course = await _courseRepository.GetCourseByIdAsync(id);

        if (course == null)
        {
            throw new NotFoundException("Khóa học không tồn tại");
        }

        var imagePublicId = course.ImagePublicId;

        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        try
        {
            if (course.Videos != null)
            {
                foreach (var video in course.Videos)
                {
                    await _courseVideoRepository.DeleteAsync(video);
                }
            }

            await _courseRepository.DeleteAsync(course);
            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        try
        {
            await photo.DeleteImageAsync(imagePublicId);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Course image deletion failed: {ex.Message}");
        }
    }
    public async Task<(bool Success, string Message)> EnrollUserInCourseAsync(int userId, int courseId)
    {
        var exists = await _enrollCourseRepository
            .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

        if (exists)
        {
            return (false, "Người dùng đã đăng ký khóa học này rồi.");
        }

        var newEnroll = new Enrollment
        {
            UserId = userId,
            CourseId = courseId,
            EnrolledDate = DateTime.UtcNow
        };

        await _enrollCourseRepository.AddAsync(newEnroll);
        await _enrollCourseRepository.SaveChangesAsync();

        return (true, "Đăng ký thành công khóa học.");
    }
    public async Task<IEnumerable<Course>> GetCoursesByUserIdAsync(int userId)
    {
        return await _courseRepository.GetCoursesByUserIdAsync(userId);
    }
    public async Task<IEnumerable<CourseVideo>> GetVideosByCourseIdAsync(int courseId)
    {
        return await _courseRepository.GetVideosByCourseIdAsync(courseId);
    }

    public async Task<CourseDetailResponse> CreateCourseWithVideosAsync(CourseCreateDto courseCreateDto)
    {
        if (courseCreateDto == null)
            throw new BadRequestException("Dữ liệu khóa học không hợp lệ.");

        if (courseCreateDto.Videos == null || !courseCreateDto.Videos.Any())
            throw new BadRequestException("Phải có ít nhất 1 video.");

        string? imageUrl = null;
        string? imagePublicId = null;

        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        try
        {
            if (courseCreateDto.Image != null)
            {
                (imageUrl, imagePublicId) = await photo.UploadImageWithPublicIdAsync(courseCreateDto.Image);
                if (string.IsNullOrEmpty(imageUrl))
                    throw new BadRequestException("Upload ảnh khóa học thất bại.");
            }

            var course = new Course
            {
                Name = courseCreateDto.Name,
                Description = courseCreateDto.Description,
                Price = courseCreateDto.Price,
                IsFree = courseCreateDto.IsFree,
                ImageUrl = imageUrl!,
                ImagePublicId = imagePublicId,
                CreatedAt = DateTime.UtcNow
            };

            await _courseRepository.AddAsync(course);

            var videoResponses = new List<VideoResponse>();

            for (var i = 0; i < courseCreateDto.Videos.Count; i++)
            {
                var videoDto = courseCreateDto.Videos[i];

                var video = new CourseVideo
                {
                    Title = videoDto.Title,
                    Url = videoDto.Url,
                    Position = i + 1,
                    CourseId = course.Id
                };

                await _courseVideoRepository.AddAsync(video);

                Recipe? recipe = null;
                if (videoDto.Recipe != null &&
                    !string.IsNullOrWhiteSpace(videoDto.Recipe.Title) &&
                    !string.IsNullOrWhiteSpace(videoDto.Recipe.Instructions))
                {
                    recipe = new Recipe
                    {
                        Title = videoDto.Recipe.Title,
                        Instructions = videoDto.Recipe.Instructions,
                        Ingredients = videoDto.Recipe.Ingredients,
                        CookingTips = videoDto.Recipe.CookingTips,
                        CourseVideoId = video.Id
                    };

                    await _recipeRepository.AddAsync(recipe);
                }

                videoResponses.Add(MapVideoResponse(video, recipe));
            }

            var response = MapCourseDetailResponse(course, videoResponses);

            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

            return response;
        }
        catch
        {
            await transaction.RollbackAsync();
            await photo.DeleteImageAsync(imagePublicId);
            throw;
        }
    }

    public async Task<bool> CheckUserEnrollmentAsync(int userId, int courseId)
    {
        return await _courseRepository.IsUserEnrolledAsync(userId, courseId);
    }
    public async Task<CourseDetailResponse> UpdateCourseWithVideosAsync(int id, CourseCreateDto courseCreateDto)
    {
        if (courseCreateDto == null)
            throw new BadRequestException("Dữ liệu khóa học không hợp lệ.");

        if (courseCreateDto.Videos == null || !courseCreateDto.Videos.Any())
            throw new BadRequestException("Phải có ít nhất 1 video.");

        var existingCourse = await _courseRepository.GetByIdAsync(id);
        if (existingCourse == null)
            throw new NotFoundException("Khóa học không tồn tại");

        var oldImagePublicId = existingCourse.ImagePublicId;
        string? imageUrl = null;
        string? imagePublicId = null;

        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        try
        {
            existingCourse.Name = courseCreateDto.Name;
            existingCourse.Description = courseCreateDto.Description;
            existingCourse.Price = courseCreateDto.Price;
            existingCourse.IsFree = courseCreateDto.IsFree;

            if (courseCreateDto.Image != null)
            {
                (imageUrl, imagePublicId) = await photo.UploadImageWithPublicIdAsync(courseCreateDto.Image);
                if (string.IsNullOrEmpty(imageUrl))
                    throw new BadRequestException("Upload ảnh khóa học thất bại.");

                existingCourse.ImageUrl = imageUrl;
                existingCourse.ImagePublicId = imagePublicId;
            }

            var existingVideos = await _courseVideoRepository.GetVideosByCourseIdAsync(id);
            await _courseVideoRepository.RemoveRange(existingVideos);

            var videoResponses = new List<VideoResponse>();

            for (var i = 0; i < courseCreateDto.Videos.Count; i++)
            {
                var videoDto = courseCreateDto.Videos[i];

                var video = new CourseVideo
                {
                    Title = videoDto.Title,
                    Url = videoDto.Url,
                    Position = i + 1,
                    CourseId = existingCourse.Id
                };

                await _courseVideoRepository.AddAsync(video);

                Recipe? recipe = null;
                if (videoDto.Recipe != null &&
                    !string.IsNullOrWhiteSpace(videoDto.Recipe.Title) &&
                    !string.IsNullOrWhiteSpace(videoDto.Recipe.Instructions))
                {
                    recipe = new Recipe
                    {
                        Title = videoDto.Recipe.Title,
                        Instructions = videoDto.Recipe.Instructions,
                        Ingredients = videoDto.Recipe.Ingredients,
                        CookingTips = videoDto.Recipe.CookingTips,
                        CourseVideoId = video.Id
                    };

                    await _recipeRepository.AddAsync(recipe);
                }

                videoResponses.Add(MapVideoResponse(video, recipe));
            }

            var response = MapCourseDetailResponse(existingCourse, videoResponses);

            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

            if (courseCreateDto.Image != null && !string.IsNullOrWhiteSpace(oldImagePublicId))
            {
                try
                {
                    await photo.DeleteImageAsync(oldImagePublicId);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Old course image deletion failed: {ex.Message}");
                }
            }

            return response;
        }
        catch
        {
            await transaction.RollbackAsync();
            await photo.DeleteImageAsync(imagePublicId);
            throw;
        }
    }

    public async Task<List<VideoResponse>> GetAllVideosByCourseIdAsync(int courseId)
    {
        // 1. Kiểm tra courseId
        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course == null)
        {
            throw new NotFoundException("Khóa học không tồn tại");
        }

        // 2. Lấy danh sách videos từ khóa học
        var videos = await _courseVideoRepository.GetAllByCourseIdAsync(courseId);

        return videos;
    }

    private static VideoResponse MapVideoResponse(CourseVideo video, Recipe? recipe)
    {
        return new VideoResponse
        {
            Id = video.Id,
            Title = video.Title,
            Url = video.Url,
            Position = video.Position,
            Recipe = recipe == null
                ? null
                : new RecipeResponse
                {
                    Id = recipe.Id,
                    Title = recipe.Title,
                    Instructions = recipe.Instructions,
                    Ingredients = recipe.Ingredients,
                    CookingTips = recipe.CookingTips
                }
        };
    }

    private static CourseDetailResponse MapCourseDetailResponse(Course course, List<VideoResponse> videos)
    {
        return new CourseDetailResponse
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
            Price = course.Price,
            ImageUrl = course.ImageUrl,
            IsFree = course.IsFree,
            CreatedAt = course.CreatedAt,
            Videos = videos
        };
    }

    private CourseResponse MapToCourseResponse(Course c)
    {
        return new CourseResponse
        {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Price = c.Price,
                ImageUrl = c.ImageUrl,
                IsFree = c.IsFree,
                CreatedAt = c.CreatedAt
        };
    }
}
