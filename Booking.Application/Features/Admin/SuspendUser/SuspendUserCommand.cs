using MediatR;

namespace Booking.Application.Features.Admin.SuspendUser;

public record SuspendUserCommand(Guid UserId) : IRequest<bool>;