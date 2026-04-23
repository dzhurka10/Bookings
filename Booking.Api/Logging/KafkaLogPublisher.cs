using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Booking.Api.Logging;

public sealed class KafkaLogPublisher : IKafkaLogPublisher, IDisposable
{
    private readonly IProducer<Null, string> _producer;
    private readonly KafkaLogOptions _options;

    public KafkaLogPublisher(IOptions<KafkaLogOptions> options)
    {
        _options = options.Value;
        _producer = new ProducerBuilder<Null, string>(new ProducerConfig
        {
            BootstrapServers = _options.BootstrapServers
        }).Build();
    }

    public Task PublishErrorAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        return PublishAsync(_options.ErrorTopic, logEvent, cancellationToken);
    }

    public Task PublishDatabaseAsync(LogEvent logEvent, CancellationToken cancellationToken = default)
    {
        return PublishAsync(_options.DatabaseTopic, logEvent, cancellationToken);
    }

    private async Task PublishAsync(string topic, LogEvent logEvent, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(logEvent);
        await _producer.ProduceAsync(topic, new Message<Null, string> { Value = payload }, cancellationToken);
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(2));
        _producer.Dispose();
    }
}
