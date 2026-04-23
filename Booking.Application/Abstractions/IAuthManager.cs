using Booking.Domain.Users;

namespace Booking.Application.Abstractions;

public interface IAuthManager
{
    string GenerateToken(User user);
}