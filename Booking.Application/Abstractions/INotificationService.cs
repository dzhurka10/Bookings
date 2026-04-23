namespace Booking.Application.Abstractions;

public interface INotificationService
{
    Task SendAsync(string userId, string title, string message);
}