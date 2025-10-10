/*
 * -----------------------------------------------------------
 * File:     GetDashboardStatsQueryHandler.cs
 * Purpose:  Handles queries for retrieving dashboard statistics.
 * Author:   Teran Sarathchandra
 * Date:     29-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Dashboard;

// Handles the GetDashboardStatsQuery to retrieve dashboard statistics using the application database context.

internal sealed class GetDashboardStatsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetDashboardStatsQuery, DashboardStats>
{
    // Handles the GetDashboardStatsQuery asynchronously and returns the dashboard statistics result
    public async Task<Result<DashboardStats>> Handle(GetDashboardStatsQuery query, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;

        int pendingReservations = await context.Bookings
            .CountAsync(b => b.EVOwnerNIC == query.EVOwnerNIC && 
                           b.Status == BookingStatus.Pending, cancellationToken);

        int approvedFutureReservations = await context.Bookings
            .CountAsync(b => b.EVOwnerNIC == query.EVOwnerNIC && 
                           b.Status == BookingStatus.Approved && 
                           b.ReservationDateTime > now, cancellationToken);

        int totalChargingHistory = await context.Bookings
            .CountAsync(b => b.EVOwnerNIC == query.EVOwnerNIC && 
                           b.Status == BookingStatus.Completed, cancellationToken);

        DashboardStats stats = new(
            pendingReservations,
            approvedFutureReservations,
            totalChargingHistory);

        return stats;
    }
}
