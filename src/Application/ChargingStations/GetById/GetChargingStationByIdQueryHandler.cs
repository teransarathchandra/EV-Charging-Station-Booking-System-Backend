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

internal sealed class GetChargingStationByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetChargingStationByIdQuery, ChargingStation>
{
    public async Task<Result<ChargingStation>> Handle(GetChargingStationByIdQuery query, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == query.Id, cancellationToken);

        if (chargingStation is null)
        {
            return Result.Failure<ChargingStation>(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        return chargingStation;
    }
}
