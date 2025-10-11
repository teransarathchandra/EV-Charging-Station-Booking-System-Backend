/*
 * -----------------------------------------------------------
 * File:     SendTestEmail.cs
 * Purpose:  Handles HTTP requests for sending test emails.
 * Author:   Dulanga Wimalagunasekara
 * Date:     04-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Email;

// Sets up the endpoint for sending a test email within the application.

internal sealed class SendTestEmail : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/email/test", async (
            [FromBody] TestEmailRequest request,
            IEmailService emailService,
            CancellationToken cancellationToken) =>
        {
            bool result = await emailService.SendEmailAsync(
                new EmailMessage(
                    request.ToEmail,
                    "Test Email - EV Charging Network",
                    GenerateTestEmailBody(request.ToName ?? "User"),
                    IsHtml: true,
                    ToName: request.ToName
                ),
                cancellationToken);

            // Returns an HTTP response indicating success or failure of sending a test email based on the result variable

            return result 
                ? Results.Ok(new { success = true, message = "Test email sent successfully!" })
                : Results.BadRequest(new { success = false, message = "Failed to send test email." });
        })
        .WithTags("Email")
        .WithName("SendTestEmail")
        .WithSummary("Send a test email")
        .WithDescription("Sends a test email to verify email service functionality")
        .Produces<object>(200)
        .Produces<object>(400);
    // Generates the email body content for a test email addressed to the specified recipient name
    }

    private static string GenerateTestEmailBody(string toName)
    {
        return $@"
        <html>
        <body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
            <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0;'>
                <h1 style='margin: 0; font-size: 28px;'>🔌 EV Charging Network</h1>
                <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Email Service Test</p>
            </div>
            
            <div style='background-color: #f8f9fa; padding: 30px; border-radius: 0 0 10px 10px; border: 1px solid #e9ecef;'>
                <h2 style='color: #333; margin-top: 0;'>Hello {toName}! 👋</h2>
                
                <p style='color: #666; line-height: 1.6; font-size: 16px;'>
                    Congratulations! Your email service is working perfectly. This is a test email to verify that 
                    the email functionality has been successfully integrated into your EV Charging Network application.
                </p>
                
                <div style='background-color: #e8f5e8; border-left: 4px solid #28a745; padding: 15px; margin: 20px 0; border-radius: 4px;'>
                    <h3 style='color: #155724; margin: 0 0 10px 0; font-size: 18px;'>✅ Email Service Features:</h3>
                    <ul style='color: #155724; margin: 0; padding-left: 20px;'>
                        <li>SMTP Configuration: ✓</li>
                        <li>HTML Email Support: ✓</li>
                        <li>Template System: ✓</li>
                        <li>Error Handling: ✓</li>
                        <li>Logging: ✓</li>
                    </ul>
                </div>
                
                <div style='background-color: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 20px 0; border-radius: 4px;'>
                    <p style='color: #856404; margin: 0; font-size: 14px;'>
                        <strong>Test Details:</strong><br/>
                        📅 Sent: {DateTime.UtcNow:dddd, MMMM dd, yyyy 'at' hh:mm tt} UTC<br/>
                        📧 From: EV Charging Network System<br/>
                        🏷️ Type: Test Email
                    </p>
                </div>
                
                <p style='color: #666; line-height: 1.6; font-size: 16px;'>
                    You can now use the email service throughout your application for:
                </p>
                
                <div style='display: grid; grid-template-columns: 1fr 1fr; gap: 15px; margin: 20px 0;'>
                    <div style='background: white; padding: 15px; border-radius: 8px; border: 1px solid #dee2e6;'>
                        <h4 style='color: #495057; margin: 0 0 8px 0;'>📨 Welcome Emails</h4>
                        <p style='color: #6c757d; font-size: 14px; margin: 0;'>New user registration</p>
                    </div>
                    <div style='background: white; padding: 15px; border-radius: 8px; border: 1px solid #dee2e6;'>
                        <h4 style='color: #495057; margin: 0 0 8px 0;'>📋 Booking Confirmations</h4>
                        <p style='color: #6c757d; font-size: 14px; margin: 0;'>Station reservations</p>
                    </div>
                    <div style='background: white; padding: 15px; border-radius: 8px; border: 1px solid #dee2e6;'>
                        <h4 style='color: #495057; margin: 0 0 8px 0;'>❌ Cancellation Notices</h4>
                        <p style='color: #6c757d; font-size: 14px; margin: 0;'>Booking cancellations</p>
                    </div>
                    <div style='background: white; padding: 15px; border-radius: 8px; border: 1px solid #dee2e6;'>
                        <h4 style='color: #495057; margin: 0 0 8px 0;'>🔐 Password Resets</h4>
                        <p style='color: #6c757d; font-size: 14px; margin: 0;'>Account security</p>
                    </div>
                </div>
                
                <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6;'>
                    <p style='color: #6c757d; font-size: 14px; margin: 0;'>
                        This email was sent from your EV Charging Network application<br/>
                        Email service is ready for production use! 🚀
                    </p>
                </div>
            </div>
        </body>
        </html>";
    }
}

public record TestEmailRequest(string ToEmail, string? ToName = null);
