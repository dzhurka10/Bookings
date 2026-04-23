using MediatR;

namespace Booking.Application.Features.Users.Register;

public record RegisterUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? PhoneNumber,
    string? ProfileImageUrl
) : IRequest<Guid>;