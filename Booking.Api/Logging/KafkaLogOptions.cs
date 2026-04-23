namespace Booking.Api.Logging;

public sealed class KafkaLogOptions
{
    public string BootstrapServers { get; init; } = "localhost:9092";
    public string ErrorTopic { get; init; } = "booking-errors";
    public string DatabaseTopic { get; init; } = "booking-database-logs";
}
