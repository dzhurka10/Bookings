namespace Booking.Api.Middleware;

public record ExceptionDetails(
    int Status,
    string Type,
    string Title,
    string Detail,
    IDictionary<string, string[]>? Errors
);