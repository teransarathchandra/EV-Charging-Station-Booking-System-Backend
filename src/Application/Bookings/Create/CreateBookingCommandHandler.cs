/*
 * -----------------------------------------------------------
 * File:     CreateBookingCommandHandler.cs
 * Purpose:  Handles commands for creating new charging station booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     21-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using MongoDB.Bson;

namespace Application.Bookings.Create;

internal sealed class CreateBookingCommandHandler(IApplicationDbContext context)
    : ICommandHandler<CreateBookingCommand, ObjectId>
{
    public async Task<Result<ObjectId>> Handle(CreateBookingCommand command, CancellationToken cancellationToken)
    {
        // Validate EV Owner exists and is active
        EVOwner? evOwner = await context.EVOwners
            .FirstOrDefaultAsync(ev => ev.NIC == command.EVOwnerNIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure<ObjectId>(
                Error.NotFound("EVOwner.NotFound", "EV owner not found"));
        }

        if (!evOwner.IsActive)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("EVOwner.NotActive", "EV owner account is not active"));
        }

        // Validate Charging Station exists and is active
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == command.ChargingStationId, cancellationToken);

        if (chargingStation is null)
        {
            return Result.Failure<ObjectId>(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        if (!chargingStation.IsActive)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("ChargingStation.NotActive", "Charging station is not active"));
        }

        // Check if EV owner has any active bookings
        bool hasActiveBooking = await context.Bookings
            .AnyAsync(b => b.EVOwnerNIC == command.EVOwnerNIC &&
                          (b.Status == BookingStatus.Pending ||
                           b.Status == BookingStatus.Approved), cancellationToken);

        if (hasActiveBooking)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("Booking.ActiveBookingExists", "EV owner already has an active booking"));
        }

        // Check if charging station has available slots for the requested time
        if (chargingStation.AvailableSlots <= 0)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("ChargingStation.NoAvailableSlots", "No available slots at the charging station"));
        }

        // Create the booking
        Booking booking = new(
            command.EVOwnerNIC,
            command.ChargingStationId,
            command.ReservationDateTime);

        context.Bookings.Add(booking);

        await context.SaveChangesAsync(cancellationToken);

        return booking.Id;
    }
}
