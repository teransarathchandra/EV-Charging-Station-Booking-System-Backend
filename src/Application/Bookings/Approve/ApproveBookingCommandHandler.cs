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
using Domain.ChargingStations;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.Approve;

// Handles the approval process for bookings by implementing ICommandHandler with dependencies on database context and QR code service

internal sealed class ApproveBookingCommandHandler(
    IApplicationDbContext context, 
    IQRCodeService qrCodeService,
    IEmailService emailService)
    : ICommandHandler<ApproveBookingCommand>
{
    // Handles the approval process for a booking asynchronously based on the provided command and cancellation token
    public async Task<Result> Handle(ApproveBookingCommand command, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken);

        // Checks if the booking object is null before proceeding

        if (booking is null)
        {
            return Result.Failure(
                Error.NotFound("Booking.NotFound", "Booking not found"));
        // Checks if the booking status is not pending before proceeding
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return Result.Failure(
                Error.Conflict("Booking.InvalidStatus", "Only pending bookings can be approved"));
        }

        // Fetch EV Owner details for email
        EVOwner? evOwner = await context.EVOwners
            .FirstOrDefaultAsync(ev => ev.NIC == booking.EVOwnerNIC, cancellationToken);

        // Fetch Charging Station details for email
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == booking.ChargingStationId, cancellationToken);

        // Generate QR code for the approved booking
        string qrCode = await qrCodeService.GenerateQRCodeAsync(booking.Id.ToString());
        
        booking.Approve(qrCode);

        await context.SaveChangesAsync(cancellationToken);

        // Send booking confirmation email to the EV owner
        if (evOwner is not null && chargingStation is not null)
        {
            string fullName = $"{evOwner.FirstName} {evOwner.LastName}";
            await emailService.SendBookingConfirmationEmailAsync(
                evOwner.Email, 
                fullName, 
                booking.EffectiveBookingNumber,
                booking.ReservationDateTime,
                chargingStation.Name,
                cancellationToken);
        }

        return Result.Success();
    }
}
