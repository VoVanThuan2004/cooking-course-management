using CookingCourseAPI.Configuration;
using CookingCourseAPI.Helpers;
using CookingCourseAPI.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace CookingCourseAPI.Services
{
    public class RefreshTokenCookieService : IRefreshTokenCookieService
    {
        private readonly CookieProperties _cookieProperties;

        public RefreshTokenCookieService(IOptions<CookieProperties> options)
        {
            _cookieProperties = options.Value;
        }

        public void Add(HttpResponse response, string rawToken)
        {
            var options = BuildCookieOptions(TokenExpirationHelper.RefreshTokenExpiration);

            response.Cookies.Append(_cookieProperties.Name, rawToken, options);
        }

        public void Clear(HttpResponse response)
        {
            // Phải dùng cùng Path/Domain với lúc tạo thì trình duyệt mới xóa được
            var options = BuildCookieOptions(TimeSpan.Zero);

            response.Cookies.Append(_cookieProperties.Name, string.Empty, options);
        }

        public string? Get(HttpRequest request)
        {
            return request.Cookies.TryGetValue(_cookieProperties.Name, out var value)
                ? value
                : null;
        }


        private CookieOptions BuildCookieOptions(TimeSpan maxAge)
        {
            var options = new CookieOptions
            {
                HttpOnly = _cookieProperties.HttpOnly,
                Secure = _cookieProperties.Secure,
                SameSite = _cookieProperties.SameSite,
                Path = _cookieProperties.Path,
                MaxAge = maxAge
            };

            if (!string.IsNullOrWhiteSpace(_cookieProperties.Domain))
            {
                options.Domain = _cookieProperties.Domain;
            }

            return options;
        }
    }
}