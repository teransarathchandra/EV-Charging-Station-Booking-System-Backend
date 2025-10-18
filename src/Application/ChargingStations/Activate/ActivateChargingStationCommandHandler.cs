/*
 * -----------------------------------------------------------
 * File:     ActivateChargingStationCommandHandler.cs
 * Purpose:  Handles commands for activating charging stations.
 * Author:   Yethmi Gamage
 * Date:     16-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.Activate;

internal sealed class ActivateChargingStationCommandHandler(
    IApplicationDbContext context)
    : ICommandHandler<ActivateChargingStationCommand>
{
    public async Task<Result> Handle(ActivateChargingStationCommand command, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == command.Id, cancellationToken);

        if (chargingStation is null)
        {
            return Result.Failure(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        if (chargingStation.IsActive)
        {
            return Result.Success();
        }

        chargingStation.EnsureOwnedCollectionsAreValid();
        chargingStation.Activate();

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
