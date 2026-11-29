using CookingCourseAPI.Models.Responses;
using Microsoft.AspNetCore.Diagnostics;

namespace CookingCourseAPI.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode = exception is BussinessException businessException
                ? businessException.StatusCode
                : StatusCodes.Status500InternalServerError;

            if (statusCode >= 500)
            {
                _logger.LogError(exception, "An unexpected error occurred.");
            }
            else
            {
                _logger.LogWarning(exception, "Business exception occurred.");
            }

            context.Response.StatusCode = statusCode;

            var response = ApiResponse<object>.FailResponse(
                statusCode == 500
                    ? "Internal server error."
                    : exception.Message
            );

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken
            );

            return true;
        }
    }
}