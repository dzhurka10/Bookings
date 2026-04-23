namespace Booking.Domain.Bookings;

public enum BookingStatus
{
    Pending = 1,
    Confirmed, 
    Rejected,
    Cancelled, 
    Completed, 
    Expired
}
