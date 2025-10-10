/*
 * -----------------------------------------------------------
 * File:     GetChargingStationStatsQuery.cs
 * Purpose:  Query for retrieving charging station statistics.
 * Author:   Yethmi Gamage
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.ChargingStations.GetStats;

public sealed record ChargingStationStats(
    int TotalStations,
    int TotalActiveStations,
    int TotalDCFastChargingStations,
    int TotalAvailableSlots);

public sealed record GetChargingStationStatsQuery : IQuery<ChargingStationStats>;
