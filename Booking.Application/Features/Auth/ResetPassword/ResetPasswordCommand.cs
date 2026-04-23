using MediatR;

namespace Booking.Application.Features.Auth.ResetPassword;

public record ResetPasswordCommand(
    string Token,
    string NewPassword
) : IRequest<bool>;