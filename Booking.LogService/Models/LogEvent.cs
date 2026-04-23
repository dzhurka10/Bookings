namespace Booking.LogService.Models;

public sealed class LogEvent
{
    public string EventType { get; init; } = null!;
    public string Source { get; init; } = null!;
    public DateTime CreatedAtUtc { get; init; }
    public string Message { get; init; } = null!;
    public string? Path { get; init; }
    public string? Method { get; init; }
    public string? UserId { get; init; }
    public string? TraceId { get; init; }
    public string? StackTrace { get; init; }
}
