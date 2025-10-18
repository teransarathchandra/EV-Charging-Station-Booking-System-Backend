/*
 * -----------------------------------------------------------
 * File:     CompleteBookingCommandHandler.cs
 * Purpose:  Handles commands for completing booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Domain.Bookings;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.Complete;

// Handles the completion process for bookings by implementing ICommandHandler with dependency on database context

internal sealed class CompleteBookingCommandHandler(
    IApplicationDbContext context,
    IEmailService emailService)
    : ICommandHandler<CompleteBookingCommand>
{
    // Handles the completion process for a booking asynchronously based on the provided command and cancellation token
    public async Task<Result> Handle(CompleteBookingCommand command, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken);

        // Checks if the booking object is null before proceeding

        if (booking is null)
        {
            return Result.Failure(
                Error.NotFound("Booking.NotFound", "Booking not found"));
        }

        // Checks if the booking status is not approved before proceeding
        if (booking.Status != BookingStatus.Approved)
        {
            return Result.Failure(
                Error.Conflict("Booking.InvalidStatus", "Only approved bookings can be completed"));
        }

        // Fetch EV Owner details for email
        EVOwner? evOwner = await context.EVOwners
            .FirstOrDefaultAsync(ev => ev.NIC == booking.EVOwnerNIC, cancellationToken);

        booking.Complete();

        await context.SaveChangesAsync(cancellationToken);

        // Send booking completion email to the EV owner
        if (evOwner is not null)
        {
            string fullName = $"{evOwner.FirstName} {evOwner.LastName}";
            string subject = "Booking Completed - Thank You for Using Our Service";
            string body = $@"
                <html>
                <body>
                    <h2>Dear {fullName},</h2>
                    <p>Your booking has been successfully completed!</p>
                    <p><strong>Booking Number:</strong> {booking.EffectiveBookingNumber}</p>
                    <p><strong>Reservation Date:</strong> {booking.ReservationDateTime:yyyy-MM-dd HH:mm}</p>
                    <p>Thank you for using our EV Charging Network. We hope to serve you again soon!</p>
                    <p>Best regards,<br/>EV Charging Network Team</p>
                </body>
                </html>";

            EmailMessage emailMessage = new(
                To: evOwner.Email,
                Subject: subject,
                Body: body,
                IsHtml: true,
                ToName: fullName);

            await emailService.SendEmailAsync(emailMessage, cancellationToken);
        }

        return Result.Success();
    }
}
