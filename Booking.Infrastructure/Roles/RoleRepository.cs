using Booking.Application.Features.Roles.Persistence;
using Booking.Domain.Roles;
using Booking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly BookingDbContext _context;

    public RoleRepository(BookingDbContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByNameAsync(
        string roleName,
        CancellationToken ct)
    {
        return await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == roleName, ct);
    }
}