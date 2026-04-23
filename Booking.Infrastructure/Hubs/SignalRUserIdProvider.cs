using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Booking.Infrastructure.Hubs;

public sealed class SignalRUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? connection.User?.FindFirstValue("jti");
    }
}
