using Booking.LogService.Kafka;
using Booking.LogService.Models;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Booking.LogService.Services;

public sealed class KafkaLogConsumerService : BackgroundService
{
    private readonly ILogger<KafkaLogConsumerService> _logger;
    private readonly ILogStore _logStore;
    private readonly KafkaLogOptions _options;

    public KafkaLogConsumerService(
        ILogger<KafkaLogConsumerService> logger,
        ILogStore logStore,
        IOptions<KafkaLogOptions> options)
    {
        _logger = logger;
        _logStore = logStore;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };

        using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        consumer.Subscribe(new[] { _options.ErrorTopic, _options.DatabaseTopic });

        _logger.LogInformation(
            "Kafka consumer started. Topics: {ErrorTopic}, {DatabaseTopic}",
            _options.ErrorTopic,
            _options.DatabaseTopic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                if (result?.Message?.Value is null)
                    continue;

                var logEvent = JsonSerializer.Deserialize<LogEvent>(result.Message.Value);
                if (logEvent is null)
                    continue;

                if (result.Topic == _options.ErrorTopic)
                {
                    _logStore.AddError(logEvent);
                }
                else if (result.Topic == _options.DatabaseTopic)
                {
                    _logStore.AddDatabase(logEvent);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Kafka consume error");
                await Task.Delay(1000, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled Kafka consumer error");
                await Task.Delay(1000, stoppingToken);
            }
        }

        consumer.Close();
        _logger.LogInformation("Kafka consumer stopped");
    }
}
