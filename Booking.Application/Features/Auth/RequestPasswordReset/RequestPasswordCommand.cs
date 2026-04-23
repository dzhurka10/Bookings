using MediatR;

namespace Booking.Application.Features.Auth.RequestPasswordReset;

public record RequestPasswordResetCommand(
    string Email
) : IRequest<bool>;