namespace CookingCourseAPI.Models.Responses
{
    public class LoginResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Role { get; set; }

        public string? AvatarUrl { get; set; }

        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public LoginResponse(
            int id,
            string name,
            string role,
            string? avatarUrl,
            string accessToken,
            string refreshToken)
        {
            Id = id;
            Name = name;
            Role = role;
            AvatarUrl = avatarUrl;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }
}