using MediatR;

namespace Booking.Application.Features.Auth.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginResponseDto>;