using Booking.Application.Features.Users.Persistence;
using MediatR;

namespace Booking.Application.Features.Admin.DeleteUser;

public class DeleteUserCommandHandler
    : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public DeleteUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(
        DeleteUserCommand request,
        CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(
            request.UserId, ct);

        if (user == null)
            throw new InvalidOperationException("User not found");

        await _userRepository.DeleteAsync(user, ct);

        return true;
    }
}