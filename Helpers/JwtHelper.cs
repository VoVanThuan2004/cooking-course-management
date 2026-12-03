using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Models.Entities;
using Microsoft.IdentityModel.Tokens;

namespace CookingCourseAPI.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;

        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user, TimeSpan expiration)
        {
            var secretKey = _configuration["Jwt:Key"]
                ?? throw new UnauthorizedException("JWT_SECRET_KEY is missing");

            var issuer = _configuration["Jwt:Issuer"]
                ?? throw new UnauthorizedException("JWT_ISSUER is missing");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Role, user.Role),
                }),

                Expires = DateTime.UtcNow.Add(expiration),

                Issuer = issuer,

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}