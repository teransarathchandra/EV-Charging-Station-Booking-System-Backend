/*
 * -----------------------------------------------------------
 * File:     UpdateChargingStationCommandHandler.cs
 * Purpose:  Handles commands for updating charging station information.
 * Author:   Yethmi Gamage
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.Update;

// Handles the command to update a charging station using the application's database context

internal sealed class UpdateChargingStationCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateChargingStationCommand>
{
    // Handles the update of a charging station asynchronously based on the provided command.
    public async Task<Result> Handle(UpdateChargingStationCommand command, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == command.Id, cancellationToken);

        // Checks if the chargingStation object is null before proceeding

        if (chargingStation is null)
        {
            return Result.Failure(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        chargingStation.Name = command.Name;
        chargingStation.Address = command.Address;
        // Preserve and update full location, including city
        chargingStation.Location = new Location(command.Latitude, command.Longitude, command.City);
        chargingStation.StationType = command.StationType;
        chargingStation.TotalSlots = command.TotalSlots;
        chargingStation.PricePerHour = command.PricePerHour;
        chargingStation.IsActive = command.IsActive;
        
        // Ensures available slots do not exceed the total slots after adjustment
        
        // Adjust available slots if total slots changed
        if (chargingStation.AvailableSlots > command.TotalSlots)
        {
            chargingStation.AvailableSlots = command.TotalSlots;
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
