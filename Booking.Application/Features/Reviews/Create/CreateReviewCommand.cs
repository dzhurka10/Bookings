using MediatR;

namespace Booking.Application.Features.Reviews.Create;

public record CreateReviewCommand(
    Guid BookingId,
    Guid GuestId,
    int Rating,
    string Comment
) : IRequest<Guid>;