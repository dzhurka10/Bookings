using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Booking.Infrastructure.Hubs;

[Authorize]
public class NotificationHub : Hub
{
}