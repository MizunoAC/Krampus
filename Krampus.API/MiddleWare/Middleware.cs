using Krampus.Application.Exceptions;
using Krampus.Application;
using Microsoft.AspNetCore.Diagnostics;

namespace Krampus.API.MiddleWare
{

    public sealed class Middleware(
        ILogger<Middleware> logger,
        IProblemDetailsService problemDetailsService) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            var (status, message) = exception switch
            {
                BadRequestException e => (StatusCodes.Status400BadRequest, e.Message),
                UnauthorizedException e => (StatusCodes.Status401Unauthorized, e.Message),
                NotFoundException e => (StatusCodes.Status404NotFound, e.Message),
                ConflictException e => (StatusCodes.Status409Conflict, e.Message),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Unhandled exception");

            httpContext.Response.StatusCode = status;
            await httpContext.Response.WriteAsJsonAsync(new ApiResponse(status, message), ct);
            return true;
        }
    }
}
