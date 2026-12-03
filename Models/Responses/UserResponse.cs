namespace CookingCourseAPI.Models.Responses
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
        public Boolean IsLocked { get; set; }
    }
}