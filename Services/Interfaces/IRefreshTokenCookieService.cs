namespace CookingCourseAPI.Services.Interfaces
{
    public interface IRefreshTokenCookieService
    {
        void Add(HttpResponse response, string rawToken);
        void Clear(HttpResponse response);
        string? Get(HttpRequest request);
    }
}