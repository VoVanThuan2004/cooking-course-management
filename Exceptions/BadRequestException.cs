using CookingCourseAPI.Exceptions;

namespace CookingCourseAPI
{
    public class BadRequestException : BussinessException
    {

        public BadRequestException(string message) : base(message, 400) { }
    }
}