using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Booking.Api.Logging;

public sealed class KafkaDbCommandLoggerProvider : ILoggerProvider
{
    private readonly IKafkaLogPublisher _publisher;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public KafkaDbCommandLoggerProvider(
        IKafkaLogPublisher publisher,
        IHttpContextAccessor httpContextAccessor)
    {
        _publisher = publisher;
        _httpContextAccessor = httpContextAccessor;
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new KafkaDbCommandLogger(categoryName, _publisher, _httpContextAccessor);
    }

    public void Dispose()
    {
    }

    private sealed class KafkaDbCommandLogger : ILogger
    {
        private const string EfCommandCategory = "Microsoft.EntityFrameworkCore.Database.Command";
        private readonly string _categoryName;
        private readonly IKafkaLogPublisher _publisher;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public KafkaDbCommandLogger(
            string categoryName,
            IKafkaLogPublisher publisher,
            IHttpContextAccessor httpContextAccessor)
        {
            _categoryName = categoryName;
            _publisher = publisher;
            _httpContextAccessor = httpContextAccessor;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => default;

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel >= LogLevel.Information;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!_categoryName.StartsWith(EfCommandCategory, StringComparison.Ordinal) ||
                logLevel < LogLevel.Information)
            {
                return;
            }

            var message = formatter(state, exception);
            if (string.IsNullOrWhiteSpace(message))
                return;

            var httpContext = _httpContextAccessor.HttpContext;
            var userId = httpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var logEvent = new LogEvent
            {
                EventType = "database",
                Source = _categoryName,
                CreatedAtUtc = DateTime.UtcNow,
                Message = message,
                Path = httpContext?.Request.Path.Value,
                Method = httpContext?.Request.Method,
                UserId = userId,
                TraceId = httpContext?.TraceIdentifier
            };

            _ = _publisher.PublishDatabaseAsync(logEvent);
        }
    }
}
