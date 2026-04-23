using MediatR;

namespace Booking.Application.Features.Bookings.Create;

public record CreateBookingCommand(
    Guid PropertyId,
    Guid GuestId,
    DateTime StartDate,
    DateTime EndDate,
    int GuestCount,
    decimal CleaningFee,
    decimal AmenitiesUpCharge,
    decimal PriceForPeriod,
    decimal TotalPrice
) : IRequest<Guid>;