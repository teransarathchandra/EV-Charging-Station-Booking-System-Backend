/*
 * -----------------------------------------------------------
 * File:     ApproveBookingCommandHandler.cs
 * Purpose:  Handles commands for approving booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     22-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.Approve;

internal sealed class ApproveBookingCommandHandler(IApplicationDbContext context, IQRCodeService qrCodeService)
    : ICommandHandler<ApproveBookingCommand>
{
    public async Task<Result> Handle(ApproveBookingCommand command, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken);

        if (booking is null)
        {
            return Result.Failure(
                Error.NotFound("Booking.NotFound", "Booking not found"));
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return Result.Failure(
                Error.Conflict("Booking.InvalidStatus", "Only pending bookings can be approved"));
        }

        // Generate QR code for the approved booking
        string qrCode = await qrCodeService.GenerateQRCodeAsync(booking.Id.ToString());
        
        booking.Approve(qrCode);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
