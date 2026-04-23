using Booking.Domain.Reviews;

namespace Booking.Application.Features.Reviews.Persistence;

public interface IReviewRepository
{
    Task AddAsync(
        Review review,
        CancellationToken cancellationToken);
    Task<Review?> GetByBookingIdAsync(
    Guid bookingId,
    CancellationToken cancellationToken);
}