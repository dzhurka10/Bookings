using Booking.Application.Features.Users.Persistence;
using MediatR;

namespace Booking.Application.Features.Admin.SuspendUser;

public class SuspendUserCommandHandler
    : IRequestHandler<SuspendUserCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public SuspendUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(
        SuspendUserCommand request,
        CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(
            request.UserId, ct);

        if (user == null)
            throw new InvalidOperationException("User not found");

        user.IsActive = false;

        await _userRepository.UpdateAsync(user, ct);

        return true;
    }
}