using Booking.Domain.Bookings;
using Booking.Domain.Estates;
using Booking.Domain.OwnerProfiles;
using Booking.Domain.Reviews;
using Booking.Domain.UserRoles;
using System.ComponentModel.DataAnnotations;

namespace Booking.Domain.Users;

public class User
{
    [Key]
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string ProfileImageUrl { get; set; } = null!;
    public bool IsActive { get; set; } 
    public DateTime? CreatedAt { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public OwnerProfile? OwnerProfile { get; set; }
    public ICollection<BookingEntity> GuestBookings { get; set; } = new List<BookingEntity>();
    public ICollection<PropertyEntity> OwnedProperties { get; set; } = new List<PropertyEntity>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
