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
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.Deactivate;

internal sealed class DeactivateChargingStationCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeactivateChargingStationCommand>
{
    public async Task<Result> Handle(DeactivateChargingStationCommand command, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == command.Id, cancellationToken);

        if (chargingStation is null)
        {
            return Result.Failure(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        if (!chargingStation.IsActive)
        {
            return Result.Failure(
                Error.Conflict("ChargingStation.AlreadyDeactivated", "Charging station is already deactivated"));
        }

        if (chargingStation.HasActiveBookings())
        {
            return Result.Failure(
                Error.Conflict("ChargingStation.HasActiveBookings", "Cannot deactivate charging station with active bookings"));
        }

        chargingStation.IsActive = false;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
