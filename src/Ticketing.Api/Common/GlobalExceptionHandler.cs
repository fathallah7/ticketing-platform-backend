using Microsoft.AspNetCore.Diagnostics;
using Ticketing.Application.Common.Exceptions;
using Ticketing.Domain.Exceptions;

namespace Ticketing.Api.Common;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(
      HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
  {
    if (exception is RequestValidationException validationException)
    {
      httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
      await httpContext.Response.WriteAsJsonAsync(
          ApiResponse<object>.Fail(validationException.Message, validationException.Errors),
          cancellationToken);
      return true;
    }

    var (statusCode, message) = exception switch
    {
      DomainException => (StatusCodes.Status400BadRequest, exception.Message),
      UnauthorizedException => (StatusCodes.Status401Unauthorized, exception.Message),
      NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
      ConflictException => (StatusCodes.Status409Conflict, exception.Message),
      _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
    };

    if (statusCode == StatusCodes.Status500InternalServerError)
      logger.LogError(exception, "Unhandled exception");

    httpContext.Response.StatusCode = statusCode;
    await httpContext.Response.WriteAsJsonAsync(
        ApiResponse<object>.Fail(message), cancellationToken);

    return true;
  }
}
