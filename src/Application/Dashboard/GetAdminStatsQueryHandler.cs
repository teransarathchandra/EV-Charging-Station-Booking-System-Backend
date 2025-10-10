/*
 * -----------------------------------------------------------
 * File:     GetAdminStatsQueryHandler.cs
 * Purpose:  Handles queries for retrieving admin dashboard statistics.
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

// Handles the GetAdminStatsQuery to retrieve administrative statistics from the database.

internal sealed class GetAdminStatsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAdminStatsQuery, AdminStats>
{
    private const decimal BookingFee = 150m; // LKR per booking

    // Handles the GetAdminStatsQuery asynchronously to retrieve administrative statistics and returns the result.

    public async Task<Result<AdminStats>> Handle(GetAdminStatsQuery query, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        DateTime todayStart = now.Date;
        DateTime todayEnd = todayStart.AddDays(1);
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime monthEnd = monthStart.AddMonths(1);

        // Get total EVOwners count
        int totalEVOwners = await context.EVOwners
            .CountAsync(cancellationToken);

        // Get total active charging stations count
        int totalActiveChargingStations = await context.ChargingStations
            .CountAsync(cs => cs.IsActive, cancellationToken);

        // Get today's bookings count
        int todaysBookings = await context.Bookings
            .CountAsync(b => b.ReservationDateTime >= todayStart && 
                           b.ReservationDateTime < todayEnd, cancellationToken);

        // Get completed bookings count for this month to calculate revenue
        int completedBookingsThisMonth = await context.Bookings
            .CountAsync(b => b.Status == BookingStatus.Completed &&
                           b.ReservationDateTime >= monthStart &&
                           b.ReservationDateTime < monthEnd, cancellationToken);

        decimal totalRevenueThisMonth = completedBookingsThisMonth * BookingFee;

        AdminStats stats = new(
            totalEVOwners,
            totalActiveChargingStations,
            todaysBookings,
            totalRevenueThisMonth);

        return stats;
    }
}
