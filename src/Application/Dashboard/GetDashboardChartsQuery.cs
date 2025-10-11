/*
 * -----------------------------------------------------------
 * File:     GetDashboardChartsQuery.cs
 * Purpose:  Query for retrieving dashboard chart data.
 * Author:   Teran Sarathchandra
 * Date:     06-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record DailyTrendData(
    string date,
    int total,
    int completed,
    int cancelled);

public sealed record GetDailyBookingsTrendQuery(int Days = 14) : IQuery<IReadOnlyList<DailyTrendData>>;

public sealed record DistributionData(
    string label,
    int value);

public sealed record GetAcDcDistributionQuery(int Days = 7) : IQuery<IReadOnlyList<DistributionData>>;

public sealed record GetBookingStatusDistributionQuery : IQuery<IReadOnlyList<DistributionData>>;

public sealed record GetCancellationReasonsQuery(int Days = 30) : IQuery<IReadOnlyList<DistributionData>>;
