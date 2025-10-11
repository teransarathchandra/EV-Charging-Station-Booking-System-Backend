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
using Application.ChargingStations.Services;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using MongoDB.Bson;

namespace Application.Bookings.Create;

// Handles the creation of a booking by processing the command and interacting with the database and availability service

internal sealed class CreateBookingCommandHandler(
    IApplicationDbContext context,
    ChargingStationAvailabilityService availabilityService)
    : ICommandHandler<CreateBookingCommand, ObjectId>
{
    public async Task<Result<ObjectId>> Handle(CreateBookingCommand command, CancellationToken cancellationToken)
    {
        // Validate EV Owner exists and is active
        EVOwner? evOwner = await context.EVOwners
            .FirstOrDefaultAsync(ev => ev.NIC == command.EVOwnerNIC, cancellationToken);

        // Checks if the event owner is null before proceeding

        if (evOwner is null)
        {
            return Result.Failure<ObjectId>(
                Error.NotFound("EVOwner.NotFound", "EV owner not found"));
        // Checks if the event owner is not active before proceeding
        }

        if (!evOwner.IsActive)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("EVOwner.NotActive", "EV owner account is not active"));
        }

        // Validate Charging Station exists and is active
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == command.ChargingStationId, cancellationToken);

        // Checks if the chargingStation object is null before proceeding

        if (chargingStation is null)
        {
            return Result.Failure<ObjectId>(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        // Checks if the charging station is inactive before proceeding
        }

        if (!chargingStation.IsActive)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("ChargingStation.NotActive", "Charging station is not active"));
        }

        // Validate reservation time constraints
        DateTime now = DateTime.UtcNow;
        DateTime endTime = command.ReservationDateTime.AddMinutes(command.DurationMinutes);

        // Checks if the reservation date and time is in the past or now

        if (command.ReservationDateTime <= now)
        {
            return Result.Failure<ObjectId>(
                Error.Failure("Booking.InThePast", "Reservation cannot be in the past"));
        // Checks if the reservation date is more than seven days from now
        }

        if (command.ReservationDateTime > now.AddDays(7))
        {
            return Result.Failure<ObjectId>(
                Error.Failure("Booking.TooFarInAdvance", "Bookings can only be made up to 7 days in advance"));
        }

        // Check if EV owner has any active bookings
        bool hasActiveBooking = await context.Bookings
            .AnyAsync(b => b.EVOwnerNIC == command.EVOwnerNIC &&
                          (b.Status == BookingStatus.Pending ||
                           b.Status == BookingStatus.Approved), cancellationToken);

        // Checks if there is an active booking present

        if (hasActiveBooking)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("Booking.ActiveBookingExists", "EV owner already has an active booking"));
        }

        // Check if the physical slot is available during the requested time
        bool isSlotAvailable = await availabilityService.IsPhysicalSlotAvailableAsync(
            command.ChargingStationId,
            command.PhysicalSlot,
            command.ReservationDateTime,
            endTime,
            cancellationToken);

        // Checks if the slot is not available before proceeding

        if (!isSlotAvailable)
        {
            return Result.Failure<ObjectId>(
                Error.Conflict("ChargingStation.SlotNotAvailable", "The requested physical slot is not available during the specified time"));
        }

        // Create the booking
        Booking booking = new(
            command.EVOwnerNIC,
            command.ChargingStationId,
            command.ReservationDateTime,
            command.PhysicalSlot,
            command.DurationMinutes);

        context.Bookings.Add(booking);
        await context.SaveChangesAsync(cancellationToken);

        return booking.Id;
    }
}
