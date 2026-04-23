using Booking.Domain.Estates;
using Booking.Domain.Reviews;
using Booking.Domain.Users;
namespace Booking.Domain.Bookings
{
    public class BookingEntity
    {
        public Guid Id { get; set; }

        public Guid PropertyId { get; set; }
        public PropertyEntity? Property { get; set; }

        public Guid GuestId { get; set; }
        public User? Guest { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int GuestCount { get; set; }

        public decimal CleaningFee { get; set; }
        public decimal AmenitiesUpCharge { get; set; }
        public decimal PriceForPeriod { get; set; }
        public decimal TotalPrice { get; set; }

        public List<BookingStatus> BookingStatuses { get; private set; } = [];

        public DateTime CreatedAt { get; set; }
        public DateTime LastModifiedAt { get; set; }

        public DateTime? CreatedOnUtc { get; set; }
        public DateTime? ConfirmedOnUtc { get; set; }
        public DateTime? RejectedOnUtc { get; set; }
        public DateTime? CompletedOnUtc { get; set; }
        public DateTime? CancelledOnUtc { get; set; }

        public Review? Review { get; set; }
    }
}
