/*
 * -----------------------------------------------------------
 * File:     GetDashboardStatsQuery.cs
 * Purpose:  Query for retrieving dashboard statistics.
 * Author:   Teran Sarathchandra
 * Date:     29-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record DashboardStats(
    int PendingReservations,
    int ApprovedFutureReservations,
    int TotalChargingHistory);

public sealed record GetDashboardStatsQuery(string EVOwnerNIC) : IQuery<DashboardStats>;

public sealed record AdminStats(
    int TotalEVOwners,
    int TotalActiveChargingStations,
    int TodaysBookings,
    decimal TotalRevenueThisMonth);

public sealed record GetAdminStatsQuery : IQuery<AdminStats>;
