
using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Helpers;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Repositories;
using CookingCourseAPI.Services.Interfaces;
using global::CookingCourseAPI.Helpers;
using global::CookingCourseAPI.Models.Entities;
using global::CookingCourseAPI.Repositories;
using global::CookingCourseAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
namespace CookingCourseAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly JwtHelper _jwtHelper;
        private readonly IRefreshTokenCookieService _refreshTokenCookieService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public AuthService(IUserRepository userRepository, IConfiguration configuration, IEmailService emailService, JwtHelper jwtHelper, IRefreshTokenCookieService refreshTokenCookieService, IRefreshTokenRepository refreshTokenRepository)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _emailService = emailService;
            _jwtHelper = jwtHelper;
            _refreshTokenCookieService = refreshTokenCookieService;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            if (await _userRepository.EmailExistsAsync(dto.Email) == true)
            {
                throw new BadRequestException("Tài khoản đã tồn tại");
            }

            // Kiểm tra password
            if (dto.Password != dto.ConfirmPassword)
            {
                throw new BadRequestException("Mật khẩu không khớp với nhau");
            }
            if (dto.Password.Length < 8)
            {
                throw new BadRequestException("Mật khẩu phải có ít nhất 8 ký tự");
            }

            var user = new User
            {
                Name = dto.Name.Trim(),
                Email = dto.Email,
                PasswordHash = PasswordHasher.Hash(dto.Password),
                Role = "User",
                AvatarUrl = "https://khoinguonsangtao.vn/wp-content/uploads/2022/08/anh-meme-meo-cute-cuc-cung.jpg",
                Bio = "Chưa cập nhật",
                IsLocked = false
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
        }

        public async Task<LoginResponse> LoginAsync(LoginDto dto, HttpRequest request, HttpResponse response)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedException("Email hoặc mật khẩu không hợp lệ");
            }

            if (user.IsLocked)
            {
                throw new UnauthorizedException("Tài khoản người dùng đã khóa");
            }

            string accessToken = _jwtHelper.GenerateToken(user, TokenExpirationHelper.AccessTokenExpiration);
            string refreshToken = _jwtHelper.GenerateToken(user, TokenExpirationHelper.RefreshTokenExpiration);

            // Lưu refresh token xuống DB
            var refreshTokenEntity = new RefreshToken
            {
                TokenHash = TokenHashHelper.Sha256Hex(refreshToken),
                User = user,                                   // hoặc UserId = user.UserId
                UserAgent = request.Headers.UserAgent.ToString(),
                IpAddress = request.HttpContext.Connection.RemoteIpAddress?.ToString(),
                ExpiredAt = DateTime.UtcNow.Add(TokenExpirationHelper.RefreshTokenExpiration)
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            // Add refresh token vào httponly cookie
            _refreshTokenCookieService.Add(response, refreshToken);

            return new LoginResponse(user.Id, user.Name, user.Role, user.AvatarUrl, accessToken);
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _userRepository.FindByEmailAsync(email);
            if (user == null)
            {
                throw new UnauthorizedException("Người dùng không hợp lệ");
            }
            

            // Tạo token reset mật khẩu sử dụng GenerateToken từ JwtHelper
            var resetToken = _jwtHelper.GenerateToken(user, TokenExpirationHelper.AccessTokenExpiration);  // Sử dụng hàm GenerateToken đã có
            var tokenExpiration = DateTime.UtcNow.AddHours(1);  // Token hết hạn trong 1 giờ

            // Lưu token và thời gian hết hạn vào cơ sở dữ liệu
            user.PasswordResetToken = resetToken;
            user.PasswordResetTokenExpiration = tokenExpiration;
            await _userRepository.UpdateAsync(user);

            // Gửi email chứa token cho người dùng
            try
            {
                // Gửi email chứa token cho người dùng
                await _emailService.SendPasswordResetEmail(user.Email, resetToken);
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        // Đặt lại mật khẩu
        public async Task ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _userRepository.FindByEmailAsync(email);
            if (user == null)
            {
                throw new UnauthorizedException("Người dùng không hợp lệ");
            }
            ;

            // Kiểm tra token và thời gian hết hạn
            if (user.PasswordResetToken != token || user.PasswordResetTokenExpiration < DateTime.UtcNow)
            {
                throw new UnauthorizedException("Token không hợp lệ hoặc đã hết hạn");
            }

            // Cập nhật mật khẩu mới
            user.PasswordHash = PasswordHasher.Hash(newPassword);
            user.PasswordResetToken = null;  // Xóa token sau khi sử dụng
            user.PasswordResetTokenExpiration = null;  // Xóa thời gian hết hạn của token
            await _userRepository.UpdateAsync(user);
        }

        // Thay đổi mật khẩu của người dùng
        public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.FindByIdAsync(userId);
            if (user == null)
            {
                throw new UnauthorizedException("Người dùng không hợp lệ");
            }
            ;

            // Kiểm tra mật khẩu hiện tại của người dùng
            if (!PasswordHasher.Verify(currentPassword, user.PasswordHash))
            {
                throw new UnauthorizedException("Mật khẩu không hợp lệ");
            }

            // Cập nhật mật khẩu mới
            user.PasswordHash = PasswordHasher.Hash(newPassword);
            await _userRepository.UpdateAsync(user);
        }

        public async Task LogoutAsync(HttpRequest request, HttpResponse response)
        {
            // Lấy mã refresh token
            string? refreshToken = _refreshTokenCookieService.Get(request);
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                Console.WriteLine("Refresh bị trống");
                _refreshTokenCookieService.Clear(response);
                return;
            }

            // Kiểm tra mã refresh token
            var refreshTokenEntity = await _refreshTokenRepository.GetByTokenHashAsync(TokenHashHelper.Sha256Hex(refreshToken));
            if (refreshTokenEntity == null)
            {
                throw new NotFoundException("Refresh token không hợp lệ");
            }

            // Kiểm tra refresh token đã hết hạn chưa
            if (refreshTokenEntity.ExpiredAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedException("Refresh token đã hết hạn");
            }

            // Xóa token khỏi DB và xóa cookie
            await _refreshTokenRepository.DeleteAsync(refreshTokenEntity);
            _refreshTokenCookieService.Clear(response);
        }

        public async Task<string> RefreshTokenAsync(HttpRequest request)
        {
            // Lấy mã refresh token
            string? refreshToken = _refreshTokenCookieService.Get(request);
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                throw new BadRequestException("Refresh token bị trống");
            }

            // Kiểm tra mã refresh token
            var refreshTokenEntity = await _refreshTokenRepository.GetByTokenHashAsync(TokenHashHelper.Sha256Hex(refreshToken));
            if (refreshTokenEntity == null)
            {
                throw new NotFoundException("Refresh token không hợp lệ");
            }

            // Kiểm tra refresh token đã hết hạn chưa
            if (refreshTokenEntity.ExpiredAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedException("Refresh token đã hết hạn");
            }

            var user = await _userRepository.GetByIdAsync(refreshTokenEntity.UserId);
            if (user == null || user.IsLocked)
            {
                throw new UnauthorizedException("Người dùng không hợp lệ");
            }

            // Tạo mới mã access token
            string accessToken = _jwtHelper.GenerateToken(user, TokenExpirationHelper.AccessTokenExpiration);

            return accessToken;
        }
    }

}


