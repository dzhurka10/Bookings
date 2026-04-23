using Booking.Application.Contracts;
using Booking.Domain.Users;

namespace Booking.Application.Features.Users.Persistence;

public interface IUserRepository : IGenericRepository<User>
{
    Task<bool> IsEmailUnique(string email, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task UpdateAsync(User user, CancellationToken cancellationToken);

    Task<User?> GetByResetTokenAsync(
    string token,
    CancellationToken cancellationToken);

    Task<User?> GetByIdWithRolesAsync(Guid id, CancellationToken ct);
    Task<List<User>> GetAllAsync(CancellationToken ct);
    Task DeleteAsync(User user, CancellationToken ct);

    Task<User> GetByIdAsync(Guid id);
}