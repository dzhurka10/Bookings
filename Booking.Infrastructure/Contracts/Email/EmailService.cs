using Booking.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Booking.Infrastructure.Contracts;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendPasswordResetEmail(string email, string resetLink)
    {
        await SendEmail(email, "Password Reset", $"Reset link: {resetLink}");
    }

    public async Task SendBookingConfirmationEmail(
        string email,
        DateTime startDate,
        DateTime endDate)
    {
        var testRecipient = _configuration["EmailTesting:BookingConfirmationRecipient"];
        var recipient = string.IsNullOrWhiteSpace(testRecipient) ? email : testRecipient;

        var content = $"Your booking is confirmed from {startDate:d} to {endDate:d}";

        if (!string.IsNullOrWhiteSpace(testRecipient))
        {
            content += $"{Environment.NewLine}{Environment.NewLine}Original guest email: {email}";
        }

        await SendEmail(recipient, "Booking Confirmation", content);
    }

    private async Task SendEmail(string toEmail, string subject, string content)
    {
        var apiKey = _configuration["SendGrid:ApiKey"];
        var fromEmail = _configuration["SendGrid:FromEmail"];
        var fromName = _configuration["SendGrid:FromName"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("SendGrid ApiKey is missing from configuration.");

        if (string.IsNullOrWhiteSpace(fromEmail))
            throw new InvalidOperationException("SendGrid FromEmail is missing from configuration.");

        if (string.IsNullOrWhiteSpace(toEmail))
            throw new InvalidOperationException("Recipient email address is null or empty.");

        _logger.LogInformation("Sending email to {ToEmail} with subject '{Subject}'", toEmail, subject);

        var client = new SendGridClient(apiKey);
        var from = new EmailAddress(fromEmail, fromName);
        var to = new EmailAddress(toEmail);

        var msg = MailHelper.CreateSingleEmail(from, to, subject, content, content);

        var response = await client.SendEmailAsync(msg);
        var responseBody = await response.Body.ReadAsStringAsync();

        _logger.LogInformation("SendGrid response: {StatusCode} - {Body}",
            response.StatusCode, responseBody);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Email failed to send. Status: {response.StatusCode}. Body: {responseBody}");
        }
    }
}