using MediatR;

namespace Booking.Application.Features.Admin.DeleteUser;

public record DeleteUserCommand(Guid UserId) : IRequest<bool>;