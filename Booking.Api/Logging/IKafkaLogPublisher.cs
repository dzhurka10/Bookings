namespace Booking.Api.Logging;

public interface IKafkaLogPublisher
{
    Task PublishErrorAsync(LogEvent logEvent, CancellationToken cancellationToken = default);
    Task PublishDatabaseAsync(LogEvent logEvent, CancellationToken cancellationToken = default);
}
