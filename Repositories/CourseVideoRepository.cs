using CookingCourseAPI.Data;
using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Repositories;
using Microsoft.EntityFrameworkCore;

public class CourseVideoRepository : GenericRepository<CourseVideo>, ICourseVideoRepository
{
    private readonly AppDbContext _context;

    public CourseVideoRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<CourseVideo?> GetByIdAsync(int id)
    {
        return await _context.CourseVideos
        .Include(cv => cv.Recipe)   // Trả về video theo ID
        .FirstOrDefaultAsync(cv => cv.Id == id);
    }

    public async Task<IEnumerable<CourseVideo>> GetAllAsync()
    {
        return await _context.CourseVideos.ToListAsync();  // Trả về danh sách tất cả video
    }

    public async Task<IEnumerable<CourseVideo>> GetVideosByCourseIdAsync(int courseId)
    {
        return await _context.CourseVideos
                             .Where(v => v.CourseId == courseId)
                             .OrderBy(v => v.Position)
                             .ThenBy(v => v.Id)
                             .ToListAsync();  // Sử dụng ToListAsync() sau khi thêm namespace
    }
    public async Task<IEnumerable<Recipe>> GetRecipesByVideoIdAsync(int videoId)
    {
        return await _context.Recipes
                             .Where(r => r.CourseVideoId == videoId)
                             .ToListAsync();
    }

    public async Task<VideoResponse> GetVideoWithRecipeAsync(int videoId)
    {
        // Lấy video và công thức 
        var video = await _context.CourseVideos
                                  .Include(v => v.Recipe)
                                  .Select(v => new VideoResponse
                                  {
                                      Id = v.Id,
                                      Title = v.Title,
                                      Url = v.Url,
                                      Position = v.Position,
                                      Recipe = new RecipeResponse
                                      {
                                          Id = v.Recipe.Id,
                                          Title = v.Recipe.Title,
                                          Instructions = v.Recipe.Instructions,
                                          Ingredients = v.Recipe.Ingredients,
                                          CookingTips = v.Recipe.CookingTips
                                      }
                                  })
                                  .FirstOrDefaultAsync(v => v.Id == videoId);

        return video;
    }
    public async Task RemoveRange(IEnumerable<CourseVideo> videos)
    {
        _context.Set<CourseVideo>().RemoveRange(videos);
        await _context.SaveChangesAsync();
    }

    public async Task<List<VideoResponse>> GetAllByCourseIdAsync(int courseId)
    {
        return await _context.CourseVideos
        .Where(c => c.CourseId == courseId)
        .OrderBy(c => c.Position)
        .ThenBy(c => c.Id)
        .Select(c => new VideoResponse
        {
            Id = c.Id,
            Title = c.Title,
            Url = c.Url,
            Position = c.Position
        })
        .ToListAsync();
    }

}
