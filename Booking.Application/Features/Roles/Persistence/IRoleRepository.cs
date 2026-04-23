using Booking.Domain.Roles;

namespace Booking.Application.Features.Roles.Persistence;

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(string roleName, CancellationToken ct);
}