using Booking.Application.Features.Users.Persistence;
using MediatR;

namespace Booking.Application.Features.Auth.ResetPassword;

public class ResetPasswordHandler
    : IRequestHandler<ResetPasswordCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public ResetPasswordHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByResetTokenAsync(
            request.Token,
            cancellationToken);

        if (user == null)
            throw new InvalidOperationException("Invalid reset token");

        if (user.PasswordResetTokenExpiry < DateTime.UtcNow)
            throw new InvalidOperationException("Token expired");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;

        await _userRepository.UpdateAsync(user, cancellationToken);

        return true;
    }
}