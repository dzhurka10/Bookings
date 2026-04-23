namespace Booking.Application.Features.Admin.GetAllUsers;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public bool IsActive { get; set; }
    public List<string> Roles { get; set; } = new();
}