namespace CookingCourseAPI.Exceptions
{
    public class UnauthorizedException : BussinessException
    {
        public UnauthorizedException(string message)
            : base(message, 401)
        {
        }
    }
}