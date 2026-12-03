using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Wrappers;

namespace CookingCourseAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> UpdateProfileAsync(int id, UpdateProfileDto dto);
        Task<UserResponse> GetProfileAsync(int id);
        Task<PagedResult<UserResponse>> GetAllUsersAsync(int page, int size);
        Task<User> SetUserLockStatusAsync(int id, bool isLocked);
        Task<User> UpdateUserRoleAsync(int id, string newRole);
        Task<bool> PermanentlyDeleteUserAsync(int id);
        Task<User?> GetUserByIdAsync(int id);
        Task<bool> ToggleUserLockAsync(int userId);

    }
}
