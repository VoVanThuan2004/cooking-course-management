
namespace CookingCourseAPI.Exceptions
{
    public class NotFoundException : BussinessException
    {
        public NotFoundException(string message) : base(message, 404) { }
    }
}