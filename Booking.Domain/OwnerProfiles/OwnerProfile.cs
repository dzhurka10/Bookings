using Booking.Domain.Estates;
using Booking.Domain.Users;
using System.ComponentModel.DataAnnotations;

namespace Booking.Domain.OwnerProfiles
{
    public class OwnerProfile
    {
        [Key]
        [Required]
        public Guid UserId { get; set; }

        public User User { get; set; } = null!;

        public string IdentityCardNumber { get; set; } = null!;
        public string VerificationStatus { get; set; } = null!;
        public string BusinessName { get; set; } = null!;
        public string CreditCard { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }
        public DateTime? LastModifiedAt { get; set; }

        public ICollection<PropertyEntity> Properties { get; set; } = new List<PropertyEntity>();
    }
}
