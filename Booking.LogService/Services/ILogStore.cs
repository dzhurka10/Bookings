using Booking.LogService.Models;

namespace Booking.LogService.Services;

public interface ILogStore
{
    void AddError(LogEvent logEvent);
    void AddDatabase(LogEvent logEvent);
    IReadOnlyList<LogEvent> GetErrors(int take);
    IReadOnlyList<LogEvent> GetDatabaseLogs(int take);
}
