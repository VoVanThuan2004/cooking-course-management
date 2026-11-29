namespace CookingCourseAPI.Helpers
{
    public static class TokenExpirationHelper
    {
        // Access Token: 15 phút
        public static readonly TimeSpan AccessTokenExpiration =
            TimeSpan.FromMinutes(15);

        // Refresh Token: 7 ngày
        public static readonly TimeSpan RefreshTokenExpiration =
            TimeSpan.FromDays(7);
    }
}