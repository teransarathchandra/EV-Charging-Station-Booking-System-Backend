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

internal sealed class CancelBookingCommandHandler(IApplicationDbContext context)
    : ICommandHandler<CancelBookingCommand>
{
    public async Task<Result> Handle(CancelBookingCommand command, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken);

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

        booking.Cancel(command.CancelledBy, command.CancellationReason);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
