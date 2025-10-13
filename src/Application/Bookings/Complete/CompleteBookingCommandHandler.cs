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
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.Complete;

// Handles the completion process for bookings by implementing ICommandHandler with dependency on database context

internal sealed class CompleteBookingCommandHandler(IApplicationDbContext context)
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

        booking.Complete();

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
