/*
 * -----------------------------------------------------------
 * File:     GetTopBusiestStationsQuery.cs
 * Purpose:  Query for retrieving top busiest charging stations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record BusyStation(
    string StationId,
    string StationName,
    int BookedSlotsToday,
    int TotalSlotsToday,
    decimal UtilizationPct);

public sealed record GetTopBusiestStationsQuery(int Limit = 5) : IQuery<IReadOnlyList<BusyStation>>;
