/*
 * -----------------------------------------------------------
 * File:     DeactivateChargingStationCommandHandler.cs
 * Purpose:  Handles commands for deactivating charging stations.
 * Author:   Yethmi Gamage
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.ChargingStations.Services;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.Deactivate;

// Handles the deactivation process for a charging station command.

internal sealed class DeactivateChargingStationCommandHandler(
    IApplicationDbContext context,
    ChargingStationAvailabilityService availabilityService)
    : ICommandHandler<DeactivateChargingStationCommand>
{
    public async Task<Result> Handle(DeactivateChargingStationCommand command, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == command.Id, cancellationToken);

        // Checks if the chargingStation object is null before proceeding

        if (chargingStation is null)
        {
            return Result.Failure(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        // Checks if the charging station is not active before proceeding
        }

        if (!chargingStation.IsActive)
        {
            return Result.Failure(
                Error.Conflict("ChargingStation.AlreadyDeactivated", "Charging station is already deactivated"));
        }

        bool hasActiveBookings = await availabilityService.HasActiveBookingsAsync(chargingStation.Id, cancellationToken);
        // Checks if there are any active bookings to process
        if (hasActiveBookings)
        {
            return Result.Failure(
                Error.Conflict("ChargingStation.HasActiveBookings", "Cannot deactivate charging station with active bookings"));
        }

        // Ensure OperatingHours collection is properly initialized before saving
        // This defensive check helps with MongoDB EF Core owned entity collections
        _ = chargingStation.OperatingHours; // This will initialize if null
        
        chargingStation.IsActive = false;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
