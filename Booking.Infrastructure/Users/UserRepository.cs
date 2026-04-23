using Booking.Application.Features.Users.Persistence;
using Booking.Domain.Users;
using Booking.Infrastructure.Data;
using Booking.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Users;

public class UserRepository
    : GenericRepository<User>, IUserRepository
{
    public UserRepository(BookingDbContext context)
        : base(context)
    { }

    public async Task<bool> IsEmailUnique(string email, CancellationToken cancellationToken)
    {
        return !await _dbSet
            .AnyAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _dbSet
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task UpdateAsync(
    User user,
    CancellationToken cancellationToken)
    {
        _context.Users.Update(user);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> GetByResetTokenAsync(
    string token,
    CancellationToken cancellationToken)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                u => u.PasswordResetToken == token,
                cancellationToken);
    }

    public async Task<User?> GetByIdWithRolesAsync(
    Guid id,
    CancellationToken ct)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<List<User>> GetAllAsync(CancellationToken ct)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ToListAsync(ct);
    }

    public async Task DeleteAsync(User user, CancellationToken ct)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<User> GetByIdAsync(Guid id)
    {
        return await _context.Users.FindAsync(id);
    }
}
