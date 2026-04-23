using Booking.Application.Features.Users.Persistence;
using Booking.Application.Features.Roles.Persistence;
using Booking.Domain.UserRoles;
using MediatR;

namespace Booking.Application.Features.Admin.AssignRole;

public class AssignRoleCommandHandler
    : IRequestHandler<AssignRoleCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;

    public AssignRoleCommandHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<bool> Handle(
        AssignRoleCommand request,
        CancellationToken ct)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(
            request.UserId, ct);

        if (user == null)
            throw new InvalidOperationException("User not found");

        var role = await _roleRepository.GetByNameAsync(
            request.RoleName, ct);

        if (role == null)
            throw new InvalidOperationException("Role not found");

        if (user.UserRoles.Any(r => r.RoleId == role.Id))
            return true;

        user.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = role.Id,
            AssignedAt = DateTime.UtcNow
        });

        await _userRepository.UpdateAsync(user, ct);

        return true;
    }
}