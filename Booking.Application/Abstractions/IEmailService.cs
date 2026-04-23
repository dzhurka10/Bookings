namespace Booking.Application.Abstractions;

public interface IEmailService
{
    Task SendPasswordResetEmail(string email, string resetLink);

    Task SendBookingConfirmationEmail(
        string email,
        DateTime startDate,
        DateTime endDate);
}