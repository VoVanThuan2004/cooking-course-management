namespace CookingCourseAPI.Exceptions
{
    public class BussinessException : Exception
    {
        public int StatusCode { get; }

        public BussinessException(string message, int statusCode = 400) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}