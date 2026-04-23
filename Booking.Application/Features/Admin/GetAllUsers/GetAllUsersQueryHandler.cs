using Booking.Application.Features.Users.Persistence;
using MediatR;

namespace Booking.Application.Features.Admin.GetAllUsers;

public class GetAllUsersQueryHandler
    : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserDto>> Handle(
        GetAllUsersQuery request,
        CancellationToken ct)
    {
        var users = await _userRepository.GetAllAsync(ct);

        return users.Select(u => new UserDto
        {
            Id = u.Id,
            Email = u.Email,
            IsActive = u.IsActive,
            Roles = u.UserRoles
                .Select(r => r.Role.Name)
                .ToList()
        }).ToList();
    }
}