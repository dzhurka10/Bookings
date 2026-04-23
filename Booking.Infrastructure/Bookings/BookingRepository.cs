using Booking.Application.Features.Bookings.Persistence;
using Booking.Domain.Bookings;
using Booking.Domain.Estates;
using Booking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly BookingDbContext _context;

    public BookingRepository(BookingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(BookingEntity booking, CancellationToken cancellationToken)
    {
        await _context.Bookings.AddAsync(booking, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken); // ← critical
    }

    public async Task<bool> ExistsOverlapAsync(
        Guid propertyId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken)
    {
        return await _context.Bookings
            .AnyAsync(b =>
                b.PropertyId == propertyId &&
                b.StartDate < endDate &&
                b.EndDate > startDate,
                cancellationToken);
    }

    public async Task<BookingEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Bookings
            .Include(b => b.Property)
            .Include(b => b.Guest)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<PropertyEntity?> GetPropertyByIdAsync(
        Guid propertyId,
        CancellationToken cancellationToken)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == propertyId, cancellationToken);
    }
}