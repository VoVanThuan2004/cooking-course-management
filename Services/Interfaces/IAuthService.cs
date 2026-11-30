using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;

namespace CookingCourseAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<LoginResponse> LoginAsync(LoginDto dto, HttpRequest request, HttpResponse response);
        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task LogoutAsync(HttpRequest request, HttpResponse response);
        Task<string> RefreshTokenAsync(HttpRequest request);
    }
}
