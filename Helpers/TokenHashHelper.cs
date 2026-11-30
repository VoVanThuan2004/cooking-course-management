using System.Security.Cryptography;
using System.Text;

namespace CookingCourseAPI.Helpers
{
    public static class TokenHashHelper
    {
        public static string Sha256Hex(string input)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes).ToLowerInvariant(); // 64 ký tự, khớp length = 64
        }
    }
}