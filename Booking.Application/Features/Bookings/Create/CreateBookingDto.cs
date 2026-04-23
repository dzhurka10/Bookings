namespace Booking.Application.Features.Bookings.Create;

public class CreateBookingDto
{
    public Guid PropertyId { get; set; }
    public Guid GuestId { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int GuestCount { get; set; }

    public decimal CleaningFee { get; set; }
    public decimal AmenitiesUpCharge { get; set; }
    public decimal PriceForPeriod { get; set; }
    public decimal TotalPrice { get; set; }
}