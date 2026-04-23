using Booking.Application.Features.Reviews.Persistence;
using Booking.Domain.Reviews;
using Booking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly BookingDbContext _context;

    public ReviewRepository(BookingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Review review,
        CancellationToken cancellationToken)
    {
        await _context.Reviews.AddAsync(
            review,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<Review?> GetByBookingIdAsync(
    Guid bookingId,
    CancellationToken cancellationToken)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(
                r => r.BookingId == bookingId,
                cancellationToken);
    }
}