using Booking.Application.Abstractions;
using Booking.Application.Features.Users.Persistence;
using MediatR;

namespace Booking.Application.Features.Auth.RequestPasswordReset;

public class RequestPasswordResetHandler
    : IRequestHandler<RequestPasswordResetCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;

    public RequestPasswordResetHandler(
        IUserRepository userRepository,
        IEmailService emailService)
    {
        _userRepository = userRepository;
        _emailService = emailService;
    }

    public async Task<bool> Handle(
        RequestPasswordResetCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(
            request.Email,
            cancellationToken);

        if (user == null)
            return true;

        var token = Guid.NewGuid().ToString();

        user.PasswordResetToken = token;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);

        await _userRepository.UpdateAsync(user, cancellationToken);

        var resetLink =
            $"https://yourapp.com/reset-password?token={token}";

        await _emailService.SendPasswordResetEmail(
            user.Email,
            resetLink);

        return true;
    }
}