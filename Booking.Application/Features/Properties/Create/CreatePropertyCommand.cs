using MediatR;

namespace Booking.Application.Features.Properties.Create;

public record CreatePropertyCommand(
    CreatePropertyDto Property
) : IRequest<Guid>;