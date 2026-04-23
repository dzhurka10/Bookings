using Booking.Application.Abstractions;
using Microsoft.AspNetCore.SignalR;
using Booking.Infrastructure.Hubs;

namespace Booking.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendAsync(string userId, string title, string message)
    {
        await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", new
        {
            Title = title,
            Message = message
        });
    }
}