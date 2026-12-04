namespace CookingCourseAPI.Services
{
    using CookingCourseAPI.Exceptions;
    using CookingCourseAPI.Models.Entities;
    using CookingCourseAPI.Models.Responses;
    using CookingCourseAPI.Repositories;
    using CookingCourseAPI.Services.Interfaces;

    public class CourseVideoService : ICourseVideoService
    {
        private readonly ICourseVideoRepository _courseVideoRepository;

        public CourseVideoService(ICourseVideoRepository courseVideoRepository)
        {
            _courseVideoRepository = courseVideoRepository;
        }

        public async Task<RecipeResponse> GetRecipesByVideoIdAsync(int videoId)
        {
            // Kiểm tra video 
            var courseVideo = await _courseVideoRepository.GetByIdAsync(videoId);
            if (courseVideo == null)
            {
                throw new NotFoundException("Video của khóa học không tồn tại");
            }

            return MapToRecipeResponse(courseVideo.Recipe);
        }
        public async Task<VideoResponse> GetVideoWithRecipesDtoByIdAsync(int videoId)
        {
            // Kiểm tra video
            var courseVideo = await _courseVideoRepository.GetByIdAsync(videoId);
            if (courseVideo == null)
            {
                throw new NotFoundException("Video của khóa học không tồn tại");
            }

            return await _courseVideoRepository.GetVideoWithRecipeAsync(videoId);
        }
        public async Task RemoveVideosByCourseIdAsync(int courseId)
        {
            var existingVideos = await _courseVideoRepository.GetVideosByCourseIdAsync(courseId);
            await _courseVideoRepository.RemoveRange(existingVideos);
        }

        private RecipeResponse MapToRecipeResponse(Recipe recipe)
        {
            return new RecipeResponse
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Instructions = recipe.Instructions,
                Ingredients = recipe.Ingredients,
                CookingTips = recipe.CookingTips
            };
        }
    }

}
