namespace CookingCourseAPI.Exceptions
{
    public class ForbiddenException : BussinessException
    {
        public ForbiddenException(string message) : base(message, 403) { }
    }
}
