using Booking.Domain.Addresses;
using Booking.Domain.Bookings;
using Booking.Domain.PropertyImages;
using Booking.Domain.Users;

namespace Booking.Domain.Estates
{
    public class PropertyEntity
    {
        public Guid Id { get; set; }

        public Guid OwnerId { get; set; }
        public User? Owner { get; set; }

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PropertyType { get; set; } = null!;

        public decimal PricePerNight { get; set; }

        public string Rules { get; set; } = null!;
        public Guid AddressId { get; set; }
        public Address? Address { get; set; }

        public int MaxGuests { get; set; }
        public TimeSpan CheckInTime { get; set; }
        public TimeSpan CheckOutTime { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsApproved { get; set; } = false;

        public DateTime CreatedAt { get; set; }
        public DateTime? LastModifiedAt { get; set; }
        public DateTime? LastBookedOnUtc { get; set; }

        public ICollection<BookingEntity> Bookings { get; set; } = new List<BookingEntity>();

        public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();

        public List<Amenity> Amenities { get; private set; } = [];
    }
}
