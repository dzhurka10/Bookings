using Booking.LogService.Models;
using System.Collections.Concurrent;

namespace Booking.LogService.Services;

public sealed class InMemoryLogStore : ILogStore
{
    private readonly ConcurrentQueue<LogEvent> _errors = new();
    private readonly ConcurrentQueue<LogEvent> _database = new();
    private const int MaxItems = 2000;

    public void AddError(LogEvent logEvent)
    {
        Enqueue(_errors, logEvent);
    }

    public void AddDatabase(LogEvent logEvent)
    {
        Enqueue(_database, logEvent);
    }

    public IReadOnlyList<LogEvent> GetErrors(int take)
    {
        return _errors.Reverse().Take(take).ToList();
    }

    public IReadOnlyList<LogEvent> GetDatabaseLogs(int take)
    {
        return _database.Reverse().Take(take).ToList();
    }

    private static void Enqueue(ConcurrentQueue<LogEvent> queue, LogEvent logEvent)
    {
        queue.Enqueue(logEvent);

        while (queue.Count > MaxItems && queue.TryDequeue(out _))
        {
        
        }
    }
}
