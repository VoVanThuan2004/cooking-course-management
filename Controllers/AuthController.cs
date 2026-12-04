using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CookingCourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            await _authService.RegisterAsync(dto);

            return Ok(
                ApiResponse<object>.SuccessResponse(null, "Đăng ký thành công")
            );
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto
        )
        {
            var result = await _authService.LoginAsync(dto, Request, Response);

            return Ok(
                ApiResponse<LoginResponse>.SuccessResponse(result, "Đăng nhập thành công")
            );
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var result = await _authService.ForgotPasswordAsync(dto.Email);
            if (!result)
                return NotFound("Không tìm thấy người dùng với email này.");
            return Ok(
                ApiResponse<object>.SuccessResponse(null, "Email đặt lại mật khẩu đã được gửi.")
            );
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto.Email, dto.Token, dto.NewPassword);

            return Ok(
                ApiResponse<object>.SuccessResponse(null, "Đặt lại mật khẩu thành công.")
            );
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("ID người dùng không hợp lệ.");
            }

            await _authService.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);

            return Ok(
                ApiResponse<object>.SuccessResponse(null, "Đổi mật khẩu thành công.")
            );
        }


        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync(Request, Response);

            return Ok(
                ApiResponse<object?>.SuccessResponse(null, "Đăng xuất tài khoản thành công")
            );
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            string accessToken = await _authService.RefreshTokenAsync(Request);

            return Ok(
                ApiResponse<string>.SuccessResponse(accessToken, "Refresh token thành công")
            );
        }
    }
}
