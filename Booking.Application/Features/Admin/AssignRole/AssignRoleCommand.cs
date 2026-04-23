using MediatR;

namespace Booking.Application.Features.Admin.AssignRole;

public record AssignRoleCommand(
    Guid UserId,
    string RoleName
) : IRequest<bool>;