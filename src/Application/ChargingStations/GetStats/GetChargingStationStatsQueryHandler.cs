/*
 * -----------------------------------------------------------
 * File:     GetChargingStationStatsQueryHandler.cs
 * Purpose:  Handles queries for retrieving charging station statistics.
 * Author:   Yethmi Gamage
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.ChargingStations.GetStats;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.GetStats;

// Handles the query to retrieve charging station statistics using the application's database context

internal sealed class GetChargingStationStatsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetChargingStationStatsQuery, ChargingStationStats>
{
    // Handles the asynchronous retrieval of charging station statistics based on the provided query.
    public async Task<Result<ChargingStationStats>> Handle(GetChargingStationStatsQuery query, CancellationToken cancellationToken)
    {
        // Get total stations count
        int totalStations = await context.ChargingStations
            .CountAsync(cancellationToken);

        // Get total active stations count
        int totalActiveStations = await context.ChargingStations
            .CountAsync(cs => cs.IsActive, cancellationToken);

        // Get total DC fast charging stations count
        int totalDCFastChargingStations = await context.ChargingStations
            .CountAsync(cs => cs.StationType == StationType.DC, cancellationToken);

        // Calculates the total number of available charging slots across all active stations

        // Get total available slots across all active stations
        int totalAvailableSlots = await context.ChargingStations
            .Where(cs => cs.IsActive)
            .SumAsync(cs => cs.AvailableSlots, cancellationToken);

        ChargingStationStats stats = new(
            totalStations,
            totalActiveStations,
            totalDCFastChargingStations,
            totalAvailableSlots);

        return stats;
    }
}
