/*
 * -----------------------------------------------------------
 * File:     CancelBookingCommandHandler.cs
 * Purpose:  Handles commands for cancelling booking reservations.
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

namespace Application.Bookings.Cancel;

// Handles the cancellation of a booking command using the application's database context.

internal sealed class CancelBookingCommandHandler(
    IApplicationDbContext context,
    IEmailService emailService)
    : ICommandHandler<CancelBookingCommand>
{
    // Handles the cancellation of a booking asynchronously based on the provided command.
    public async Task<Result> Handle(CancelBookingCommand command, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken);

        // Checks if the booking object is null before proceeding

        if (booking is null)
        {
            return Result.Failure(
                Error.NotFound("Booking.NotFound", "Booking not found"));
        }

        if (!booking.CanBeModified())
        {
            return Result.Failure(
                Error.Conflict("Booking.CancellationTooLate", "Booking cannot be cancelled within 12 hours of reservation time"));
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            return Result.Failure(
                Error.Conflict("Booking.AlreadyCancelled", "Booking is already cancelled"));
        }

        if (booking.Status == BookingStatus.Completed)
        {
            return Result.Failure(
                Error.Conflict("Booking.AlreadyCompleted", "Cannot cancel a completed booking"));
        }

        // Fetch EV Owner details for email
        EVOwner? evOwner = await context.EVOwners
            .FirstOrDefaultAsync(ev => ev.NIC == booking.EVOwnerNIC, cancellationToken);

        booking.Cancel(command.CancelledBy, command.CancellationReason);

        await context.SaveChangesAsync(cancellationToken);

        // Send booking cancellation email to the EV owner
        if (evOwner is not null)
        {
            string fullName = $"{evOwner.FirstName} {evOwner.LastName}";
            await emailService.SendBookingCancellationEmailAsync(
                evOwner.Email,
                fullName,
                booking.EffectiveBookingNumber,
                command.CancellationReason,
                cancellationToken);
        }

        return Result.Success();
    }
}
