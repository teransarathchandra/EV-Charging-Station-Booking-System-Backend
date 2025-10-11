/*
 * -----------------------------------------------------------
 * File:     GetChargingStationByIdQueryHandler.cs
 * Purpose:  Handles queries for retrieving a charging station by ID.
 * Author:   Yethmi Gamage
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.GetById;

// Handles queries to retrieve a ChargingStation by its ID from the database context.

internal sealed class GetChargingStationByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetChargingStationByIdQuery, ChargingStation>
{
    // Handles the query to retrieve a charging station by its ID asynchronously.
    public async Task<Result<ChargingStation>> Handle(GetChargingStationByIdQuery query, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == query.Id, cancellationToken);

        // Checks if the chargingStation object is null before proceeding

        if (chargingStation is null)
        {
            return Result.Failure<ChargingStation>(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        return chargingStation;
    }
}
