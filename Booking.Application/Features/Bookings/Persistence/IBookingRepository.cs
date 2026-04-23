using Booking.Domain.Bookings;
using Booking.Domain.Estates;

namespace Booking.Application.Features.Bookings.Persistence;

public interface IBookingRepository
{
    Task AddAsync(
        BookingEntity booking,
        CancellationToken cancellationToken);

    Task<bool> ExistsOverlapAsync(
        Guid propertyId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken);

    Task<BookingEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<PropertyEntity?> GetPropertyByIdAsync(
        Guid propertyId,
        CancellationToken cancellationToken);
}