/*
 * -----------------------------------------------------------
 * File:     GetDashboardChartsQueryHandler.cs
 * Purpose:  Handles queries for retrieving dashboard chart data.
 * Author:   Teran Sarathchandra
 * Date:     06-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Dashboard;

// Handles queries to retrieve daily bookings trend data for the current user from the database.

internal sealed class GetDailyBookingsTrendQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetDailyBookingsTrendQuery, IReadOnlyList<DailyTrendData>>
{
    // Handles the query to retrieve daily booking trend data asynchronously
    public async Task<Result<IReadOnlyList<DailyTrendData>>> Handle(GetDailyBookingsTrendQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime startDate = utcNow.Date.AddDays(-query.Days + 1); // Fix: Include today in the range

        // Get assigned station IDs for Station Operators
        List<ObjectId> assignedStationIds = userContext.IsStationOperator 
            ? await userContext.GetAssignedStationIdsAsync() 
            : [];

        // Generate daily trend data
        List<DailyTrendData> trendData = new();
        
        // Loop to iterate through each day in the specified range based on query.Days
        
        for (int i = 0; i < query.Days; i++)
        {
            DateTime dayStart = startDate.AddDays(i).Date;
            DateTime dayEnd = dayStart.AddDays(1);
            
            // Filter by CreatedDate to show when bookings were made
            IQueryable<Booking> bookingsQuery = context.Bookings
                .Where(b => b.CreatedDate.Date >= dayStart && b.CreatedDate.Date < dayEnd);

            // Filters data based on assigned station IDs for station operators

            // Apply station filtering for Station Operators
            if (userContext.IsStationOperator && assignedStationIds.Count > 0)
            {
                bookingsQuery = bookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
            }
            
            int totalBookings = await bookingsQuery
                .CountAsync(cancellationToken);
                
            int completedBookings = await bookingsQuery
                .CountAsync(b => b.Status == BookingStatus.Completed, cancellationToken);
                               
            int cancelledBookings = await bookingsQuery
                .CountAsync(b => b.Status == BookingStatus.Cancelled, cancellationToken);

            trendData.Add(new DailyTrendData(
                dayStart.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                totalBookings,
                completedBookings,
                cancelledBookings));
        }

        return Result.Success<IReadOnlyList<DailyTrendData>>(trendData);
    // Handles queries to retrieve AC/DC distribution data using the application's database context and user context
    }
}

internal sealed class GetAcDcDistributionQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetAcDcDistributionQuery, IReadOnlyList<DistributionData>>
{
    // Handles the query to asynchronously retrieve a read-only list of distribution data results.
    public async Task<Result<IReadOnlyList<DistributionData>>> Handle(GetAcDcDistributionQuery query, CancellationToken cancellationToken)
    {
        IQueryable<ChargingStation> stationsQuery = context.ChargingStations.AsQueryable();

        List<ObjectId> assignedStationIds = [];
        _ = query;

        // Apply station scoping for station operators
        if (userContext.IsStationOperator)
        {
            assignedStationIds = await userContext.GetAssignedStationIdsAsync();

            if (assignedStationIds.Count == 0)
            {
                List<DistributionData> emptyDistribution =
                [
                    new DistributionData("AC", 0),
                    new DistributionData("DC", 0)
                ];

                return Result.Success<IReadOnlyList<DistributionData>>(emptyDistribution);
            }

            stationsQuery = stationsQuery.Where(station => assignedStationIds.Contains(station.Id));
        }

        int acStations = await stationsQuery
            .Where(station => station.StationType == StationType.AC)
            .CountAsync(cancellationToken);

        int dcStations = await stationsQuery
            .Where(station => station.StationType == StationType.DC)
            .CountAsync(cancellationToken);

        List<DistributionData> distribution =
        [
            new DistributionData("AC", acStations),
            new DistributionData("DC", dcStations)
        ];

        return Result.Success<IReadOnlyList<DistributionData>>(distribution);
    // Handles the GetBookingStatusDistributionQuery to retrieve booking status distribution data.
    }
}

internal sealed class GetBookingStatusDistributionQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetBookingStatusDistributionQuery, IReadOnlyList<DistributionData>>
{
    // Handles the query to retrieve booking status distribution data asynchronously
    public async Task<Result<IReadOnlyList<DistributionData>>> Handle(GetBookingStatusDistributionQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime todayStart = utcNow.Date;
        DateTime todayEnd = todayStart.AddDays(1);

        // Get assigned station IDs for Station Operators
        List<ObjectId> assignedStationIds = userContext.IsStationOperator 
            ? await userContext.GetAssignedStationIdsAsync() 
            : [];

        IQueryable<Booking> bookingsQuery = context.Bookings
            .Where(b => b.CreatedDate >= todayStart && b.CreatedDate < todayEnd);

        // Filters data based on assigned stations for station operators

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            bookingsQuery = bookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
        }

        int pendingCount = await bookingsQuery
            .CountAsync(b => b.Status == BookingStatus.Pending, cancellationToken);

        int approvedCount = await bookingsQuery
            .CountAsync(b => b.Status == BookingStatus.Approved, cancellationToken);

        int completedCount = await bookingsQuery
            .CountAsync(b => b.Status == BookingStatus.Completed, cancellationToken);

        int cancelledCount = await bookingsQuery
            .CountAsync(b => b.Status == BookingStatus.Cancelled, cancellationToken);

        // Initializes a list of DistributionData objects with predefined elements

        List<DistributionData> distribution = new()
        {
            new DistributionData("Pending", pendingCount),
            new DistributionData("Approved", approvedCount),
            new DistributionData("Completed", completedCount),
            new DistributionData("Cancelled", cancelledCount)
        };

        return Result.Success<IReadOnlyList<DistributionData>>(distribution);
    // Handles queries to retrieve cancellation reasons using the application's database context and user context
    }
}

internal sealed class GetCancellationReasonsQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetCancellationReasonsQuery, IReadOnlyList<DistributionData>>
{
    // Handles the query to retrieve a list of cancellation reasons asynchronously.
    public async Task<Result<IReadOnlyList<DistributionData>>> Handle(GetCancellationReasonsQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime startDate = utcNow.Date.AddDays(-query.Days);
        DateTime endDate = utcNow.Date.AddDays(1);

        // Get assigned station IDs for Station Operators
        List<ObjectId> assignedStationIds = userContext.IsStationOperator 
            ? await userContext.GetAssignedStationIdsAsync() 
            : [];

        IQueryable<Booking> bookingsQuery = context.Bookings
            .Where(b => b.Status == BookingStatus.Cancelled &&
                       b.CancelledDate.HasValue &&
                       b.CancelledDate.Value >= startDate &&
                       b.CancelledDate.Value < endDate);

        // Filters data based on assigned stations for station operators

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            bookingsQuery = bookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
        }

        // Get the data and perform grouping in memory to avoid MongoDB LINQ issues
        List<Booking> cancelledBookings = await bookingsQuery.ToListAsync(cancellationToken);

        // Groups cancelled bookings by reason and prepares data for distribution analysis

        IReadOnlyList<DistributionData> reasonsDistribution = cancelledBookings
            .GroupBy(b => b.CancellationReason ?? "No reason provided")
            .Select(g => new DistributionData(g.Key, g.Count()))
            .OrderByDescending(d => d.value)
            .ToList();

        return Result.Success(reasonsDistribution);
    }
}
