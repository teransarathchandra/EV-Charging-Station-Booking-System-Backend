/*
 * -----------------------------------------------------------
 * File:     CreateChargingStationCommandHandler.cs
 * Purpose:  Handles commands for creating new charging stations.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;

namespace Application.ChargingStations.Create;

// Handles the creation of a new charging station and returns its ObjectId.

internal sealed class CreateChargingStationCommandHandler(
    IApplicationDbContext context)
    : ICommandHandler<CreateChargingStationCommand, ObjectId>
{
    public async Task<Result<ObjectId>> Handle(CreateChargingStationCommand command, CancellationToken cancellationToken)
    {
        // Use the city provided from the frontend (already detected via Google Places API)
        string city = !string.IsNullOrWhiteSpace(command.City) ? command.City : "Unknown City";

        Location location = new(command.Latitude, command.Longitude, city);
        
        ChargingStation chargingStation = new(
            command.Name,
            location,
            command.StationType,
            command.TotalSlots,
            command.PricePerHour,
            command.CreatedBy);

        context.ChargingStations.Add(chargingStation);

        await context.SaveChangesAsync(cancellationToken);

        return chargingStation.Id;
    }
}
