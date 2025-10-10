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
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.Cancel;

// Handles the cancellation of a booking command using the application's database context.

internal sealed class CancelBookingCommandHandler(IApplicationDbContext context)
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
        // Checks if the booking can be modified before proceeding
        }

        if (!booking.CanBeModified())
        {
            return Result.Failure(
                Error.Conflict("Booking.CancellationTooLate", "Booking cannot be cancelled within 12 hours of reservation time"));
        // Checks if the booking has been canceled
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            return Result.Failure(
                Error.Conflict("Booking.AlreadyCancelled", "Booking is already cancelled"));
        // Checks if the booking status is marked as completed
        }

        if (booking.Status == BookingStatus.Completed)
        {
            return Result.Failure(
                Error.Conflict("Booking.AlreadyCompleted", "Cannot cancel a completed booking"));
        }

        booking.Cancel(command.CancelledBy, command.CancellationReason);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
