using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CookingCourseAPI.Models.Entities;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;

namespace CookingCourseAPI.Helpers
{
    public static class JwtHelper
    {
        private static readonly string SecretKey = "A9!k72#Bd4$XzP0q!Lm5v@N1oR3e*UyCw6^GTzJh8&WsdMb9#A0VxZ%fE7HyKtLp"; // Nên đưa vào appsettings
        private static readonly string Issuer = "CookingCourseAPI"; // Phải trùng với ValidIssuer

        public static string GenerateToken(User user, TimeSpan expiration)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("id", user.Id.ToString()),
                    new Claim("name", user.Name),
                    new Claim("role", user.Role),
                }),

                Expires = DateTime.UtcNow.Add(expiration),

                Issuer = Issuer,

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
