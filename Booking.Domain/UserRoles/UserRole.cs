using Booking.Domain.Roles;
using Booking.Domain.Users;
namespace Booking.Domain.UserRoles
{
    public class UserRole
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = new User();

        public Guid RoleId { get; set; }
        public Role Role { get; set; } = new Role();

        public DateTime AssignedAt { get; set; }
    }
}
