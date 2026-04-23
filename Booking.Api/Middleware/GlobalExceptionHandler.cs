using Booking.Api.Logging;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Booking.Api.Middleware;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IKafkaLogPublisher kafkaLogPublisher)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
        var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

        _ = kafkaLogPublisher.PublishErrorAsync(new LogEvent
        {
            EventType = "error",
            Source = "Booking.Api",
            CreatedAtUtc = DateTime.UtcNow,
            Message = exception.Message,
            Path = httpContext.Request.Path.Value,
            Method = httpContext.Request.Method,
            UserId = userId,
            TraceId = httpContext.TraceIdentifier,
            StackTrace = exception.StackTrace
        }, cancellationToken);

        var details = GetExceptionDetails(exception);

        var problem = new ProblemDetails
        {
            Status = details.Status,
            Type = details.Type,
            Title = details.Title,
            Detail = details.Detail
        };

        if (details.Errors is not null)
            problem.Extensions["errors"] = details.Errors;

        httpContext.Response.StatusCode = details.Status;

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }

    private static ExceptionDetails GetExceptionDetails(Exception exception)
    {
        return exception switch
        {
            ValidationException => new ExceptionDetails(
                StatusCodes.Status400BadRequest,
                "https://httpstatuses.com/400",
                "Validation Error",
                "One or more validation errors occurred.",
                exception is ValidationException validationException
                    ? validationException.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray())
                    : null
            ),

            UnauthorizedAccessException => new ExceptionDetails(
                StatusCodes.Status401Unauthorized,
                "https://httpstatuses.com/401",
                "Unauthorized",
                "You are not authorized.",
                null
            ),

            ArgumentException => new ExceptionDetails(
                StatusCodes.Status400BadRequest,
                "https://httpstatuses.com/400",
                "Bad Request",
                exception.Message,
                null
            ),

            InvalidOperationException => new ExceptionDetails(
                StatusCodes.Status400BadRequest,
                "https://httpstatuses.com/400",
                "Invalid Operation",
                exception.Message,
                null
            ),

            BadHttpRequestException => new ExceptionDetails(
                StatusCodes.Status400BadRequest,
                "https://httpstatuses.com/400",
                "Bad Request",
                exception.InnerException?.Message ?? exception.Message,
                null
            ),

            _ => new ExceptionDetails(
                StatusCodes.Status500InternalServerError,
                "https://httpstatuses.com/500",
                "Server Error",
                "An unexpected error occurred.",
                null
            )
        };
    }
}