namespace Application.Abstractions.Services;

public record EmailMessage(
    string To,
    string Subject,
    string Body,
    bool IsHtml = true,
    string? From = null,
    string? ToName = null);

public interface IEmailService
{
    Task<bool> SendEmailAsync(EmailMessage emailMessage, CancellationToken cancellationToken = default);
    Task<bool> SendBulkEmailAsync(IEnumerable<EmailMessage> emailMessages, CancellationToken cancellationToken = default);
    Task<bool> SendWelcomeEmailAsync(string toEmail, string toName, CancellationToken cancellationToken = default);
    Task<bool> SendBookingConfirmationEmailAsync(string toEmail, string toName, string bookingId, DateTime reservationDateTime, string stationName, CancellationToken cancellationToken = default);
    Task<bool> SendBookingCancellationEmailAsync(string toEmail, string toName, string bookingId, string reason, CancellationToken cancellationToken = default);
    Task<bool> SendPasswordResetEmailAsync(string toEmail, string toName, string resetToken, CancellationToken cancellationToken = default);
}
