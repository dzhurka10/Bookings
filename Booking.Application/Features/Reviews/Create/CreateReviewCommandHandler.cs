using Booking.Application.Features.Bookings.Persistence;
using Booking.Application.Features.Reviews.Persistence;
using Booking.Domain.Bookings;
using Booking.Domain.Reviews;
using MediatR;

namespace Booking.Application.Features.Reviews.Create;

public class CreateReviewCommandHandler
    : IRequestHandler<CreateReviewCommand, Guid>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IReviewRepository _reviewRepository;

    public CreateReviewCommandHandler(
        IBookingRepository bookingRepository,
        IReviewRepository reviewRepository)
    {
        _bookingRepository = bookingRepository;
        _reviewRepository = reviewRepository;
    }

    public async Task<Guid> Handle(
        CreateReviewCommand request,
        CancellationToken cancellationToken)
    {
        var booking = await _bookingRepository.GetByIdAsync(
            request.BookingId,
            cancellationToken);

        if (booking == null)
            throw new InvalidOperationException("Booking not found");


        if (booking.GuestId != request.GuestId)
            throw new InvalidOperationException("You can only review your own booking");

        if (!booking.BookingStatuses.Contains(BookingStatus.Completed))
            throw new InvalidOperationException("Review allowed only after completed booking");

        var existingReview = await _reviewRepository
    .GetByBookingIdAsync(request.BookingId, cancellationToken);

        if (existingReview != null)
            throw new InvalidOperationException("Review already exists for this booking");


        var review = new Review
        {
            Id = Guid.NewGuid(),
            BookingId = request.BookingId,
            GuestId = request.GuestId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review, cancellationToken);

        return review.Id;
    }
}