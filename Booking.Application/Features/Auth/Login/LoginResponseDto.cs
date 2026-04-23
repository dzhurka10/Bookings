namespace Booking.Application.Features.Auth.Login;

public class LoginResponseDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = null!;
    public List<string> UserRoles { get; set; } = new();
    public string Token { get; set; } = null!;
}