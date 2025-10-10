using Application.Abstractions.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Infrastructure.Services.Email;

internal sealed class EmailService : IEmailService
{
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<EmailService> _logger;

    // Initializes EmailService with configuration options and logging capabilities

    public EmailService(IOptions<EmailOptions> emailOptions, ILogger<EmailService> logger)
    {
        _emailOptions = emailOptions.Value;
        _logger = logger;
    // Sends an email message asynchronously and returns a boolean indicating success or failure
    }

    public async Task<bool> SendEmailAsync(EmailMessage emailMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            using SmtpClient client = CreateSmtpClient();
            using MailMessage mailMessage = CreateMailMessage(emailMessage);

            await client.SendMailAsync(mailMessage, cancellationToken);
            
            _logger.LogInformation("Email sent successfully to {To} with subject '{Subject}'", 
                emailMessage.To, emailMessage.Subject);
            
            return true;
        // Handles exceptions that occur within the try block
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To} with subject '{Subject}'", 
                emailMessage.To, emailMessage.Subject);
            
            return false;
        // Sends multiple email messages asynchronously in bulk.
        }
    }

    public async Task<bool> SendBulkEmailAsync(IEnumerable<EmailMessage> emailMessages, CancellationToken cancellationToken = default)
    {
        List<bool> results = new();

        // Iterates through each EmailMessage in the emailMessages collection

        foreach (EmailMessage emailMessage in emailMessages)
        {
            // Checks if the operation has been canceled via the cancellation token
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            bool result = await SendEmailAsync(emailMessage, cancellationToken);
            results.Add(result);

            // Add small delay between emails to avoid rate limiting
            await Task.Delay(100, cancellationToken);
        }

        int successCount = results.Count(r => r);
        int totalCount = results.Count;

        _logger.LogInformation("Bulk email completed: {SuccessCount}/{TotalCount} emails sent successfully", 
            successCount, totalCount);

        return successCount == totalCount;
    // Sends a welcome email asynchronously to the specified recipient.
    }

    public async Task<bool> SendWelcomeEmailAsync(string toEmail, string toName, CancellationToken cancellationToken = default)
    {
        string subject = "Welcome to EV Charging Network!";
        string body = GenerateWelcomeEmailBody(toName);

        var emailMessage = new EmailMessage(toEmail, subject, body, IsHtml: true, ToName: toName);
        return await SendEmailAsync(emailMessage, cancellationToken);
    }

    public async Task<bool> SendBookingConfirmationEmailAsync(string toEmail, string toName, string bookingId, 
        DateTime reservationDateTime, string stationName, CancellationToken cancellationToken = default)
    {
        string subject = "Booking Confirmation - EV Charging Station";
        string body = GenerateBookingConfirmationEmailBody(toName, bookingId, reservationDateTime, stationName);

        var emailMessage = new EmailMessage(toEmail, subject, body, IsHtml: true, ToName: toName);
        return await SendEmailAsync(emailMessage, cancellationToken);
    }

    public async Task<bool> SendBookingCancellationEmailAsync(string toEmail, string toName, string bookingId, 
        string reason, CancellationToken cancellationToken = default)
    {
        string subject = "Booking Cancellation - EV Charging Station";
        string body = GenerateBookingCancellationEmailBody(toName, bookingId, reason);

        var emailMessage = new EmailMessage(toEmail, subject, body, IsHtml: true, ToName: toName);
        return await SendEmailAsync(emailMessage, cancellationToken);
    }

    public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string toName, string resetToken, 
        CancellationToken cancellationToken = default)
    {
        string subject = "Password Reset Request - EV Charging Network";
        string body = GeneratePasswordResetEmailBody(toName, resetToken);

        var emailMessage = new EmailMessage(toEmail, subject, body, IsHtml: true, ToName: toName);
        return await SendEmailAsync(emailMessage, cancellationToken);
    // Creates and configures an SMTP client for sending emails
    }

    private SmtpClient CreateSmtpClient()
    {
        // Initializes an SMTP client with specified host and port for sending emails
        var client = new SmtpClient(_emailOptions.Host, _emailOptions.Port)
        {
            Credentials = new NetworkCredential(_emailOptions.Username, _emailOptions.Password),
            EnableSsl = _emailOptions.EnableSsl,
            Timeout = _emailOptions.TimeoutMs
        };

        return client;
    // Creates and configures a MailMessage object based on the provided EmailMessage data
    }

    private MailMessage CreateMailMessage(EmailMessage emailMessage)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(emailMessage.From ?? _emailOptions.FromEmail, _emailOptions.FromName),
            Subject = emailMessage.Subject,
            Body = emailMessage.Body,
            IsBodyHtml = emailMessage.IsHtml,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };

        // Checks if the recipient's name in the email message is not null or empty

        if (!string.IsNullOrEmpty(emailMessage.ToName))
        {
            mailMessage.To.Add(new MailAddress(emailMessage.To, emailMessage.ToName));
        }
        else
        {
            mailMessage.To.Add(emailMessage.To);
        }

        return mailMessage;
    // Generates the email body content for a welcome message to the specified recipient name
    }

    private static string GenerateWelcomeEmailBody(string toName)
    {
        return $@"
        <html>
        <body>
            <h2>Welcome to EV Charging Network!</h2>
            <p>Dear {toName},</p>
            <p>Thank you for joining our EV Charging Network. We're excited to help you power your electric vehicle journey!</p>
            <p>With our network, you can:</p>
            <ul>
                <li>Find nearby charging stations</li>
                <li>Book charging slots in advance</li>
                <li>Track your charging history</li>
                <li>Manage your account and preferences</li>
            </ul>
            <p>If you have any questions, please don't hesitate to contact our support team.</p>
            <p>Best regards,<br/>EV Charging Network Team</p>
        </body>
        </html>";
    }

    private static string GenerateBookingConfirmationEmailBody(string toName, string bookingId, 
        DateTime reservationDateTime, string stationName)
    {
        return $@"
        <html>
        <body>
            <h2>Booking Confirmation</h2>
            <p>Dear {toName},</p>
            <p>Your charging station booking has been confirmed!</p>
            <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                <h3>Booking Details:</h3>
                <p><strong>Booking ID:</strong> {bookingId}</p>
                <p><strong>Station:</strong> {stationName}</p>
                <p><strong>Date & Time:</strong> {reservationDateTime:dddd, MMMM dd, yyyy 'at' hh:mm tt}</p>
            </div>
            <p>Please arrive on time and have your booking ID ready. You can show this email or use the QR code in the app.</p>
            <p>Safe travels!<br/>EV Charging Network Team</p>
        </body>
        </html>";
    // Generates the email body content for booking cancellation notifications.
    }

    private static string GenerateBookingCancellationEmailBody(string toName, string bookingId, string reason)
    {
        return $@"
        <html>
        <body>
            <h2>Booking Cancellation</h2>
            <p>Dear {toName},</p>
            <p>Your charging station booking has been cancelled.</p>
            <div style='background-color: #ffebee; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                <h3>Cancellation Details:</h3>
                <p><strong>Booking ID:</strong> {bookingId}</p>
                <p><strong>Reason:</strong> {reason}</p>
                <p><strong>Cancelled on:</strong> {DateTime.UtcNow:dddd, MMMM dd, yyyy 'at' hh:mm tt} UTC</p>
            </div>
            <p>You can make a new booking anytime through our app or website.</p>
            <p>Best regards,<br/>EV Charging Network Team</p>
        </body>
        </html>";
    // Generates the email body content for password reset instructions using recipient's name and reset token
    }

    private static string GeneratePasswordResetEmailBody(string toName, string resetToken)
    {
        return $@"
        <html>
        <body>
            <h2>Password Reset Request</h2>
            <p>Dear {toName},</p>
            <p>You requested a password reset for your EV Charging Network account.</p>
            <div style='background-color: #e3f2fd; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                <p><strong>Reset Token:</strong> {resetToken}</p>
                <p>This token will expire in 24 hours for security reasons.</p>
            </div>
            <p>If you did not request this password reset, please ignore this email and your password will remain unchanged.</p>
            <p>For security reasons, please do not share this token with anyone.</p>
            <p>Best regards,<br/>EV Charging Network Team</p>
        </body>
        </html>";
    }
}
