namespace CookingCourseAPI.Services.Interfaces
{
    using CookingCourseAPI.DTOs;
    using CookingCourseAPI.Models.Entities;
    using CookingCourseAPI.Models.Responses;


    public interface ICourseVideoService
    {
        Task<RecipeResponse> GetRecipesByVideoIdAsync(int videoId);
        Task<VideoResponse> GetVideoWithRecipesDtoByIdAsync(int videoId);
        Task RemoveVideosByCourseIdAsync(int courseId);
    }

}
