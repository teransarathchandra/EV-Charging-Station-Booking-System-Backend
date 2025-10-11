/*
 * -----------------------------------------------------------
 * File:     GetTopBusiestStationsQueryHandler.cs
 * Purpose:  Handles queries for retrieving top busiest charging stations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.Dashboard;

// Handles queries to retrieve the top busiest stations using the application's database context and user context.

internal sealed class GetTopBusiestStationsQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetTopBusiestStationsQuery, IReadOnlyList<BusyStation>>
{
    // Handles the query to retrieve the list of the busiest stations asynchronously
    public async Task<Result<IReadOnlyList<BusyStation>>> Handle(GetTopBusiestStationsQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime todayStart = utcNow.Date;
        DateTime todayEnd = todayStart.AddDays(1);

        // Get assigned station IDs for Station Operators
        List<ObjectId> assignedStationIds = userContext.IsStationOperator 
            ? await userContext.GetAssignedStationIdsAsync() 
            : [];

        // Get stations with their booking counts for today
        List<BusyStation> busyStations = new();

        IQueryable<Domain.ChargingStations.ChargingStation> stationsQuery = context.ChargingStations
            .Where(s => s.IsActive);

        // Filters data based on assigned stations for station operators

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            stationsQuery = stationsQuery.Where(s => assignedStationIds.Contains(s.Id));
        }

        IReadOnlyList<Domain.ChargingStations.ChargingStation> stations = await stationsQuery
            .ToListAsync(cancellationToken);

        // Iterates through each charging station in the collection of stations

        foreach (Domain.ChargingStations.ChargingStation station in stations)
        {
            int bookedSlotsToday = await context.Bookings
                .CountAsync(b => b.ChargingStationId == station.Id &&
                               b.ReservationDateTime >= todayStart &&
                               b.ReservationDateTime < todayEnd &&
                               (b.Status == BookingStatus.Approved || 
                                b.Status == BookingStatus.Completed), cancellationToken);

            int totalSlotsToday = station.TotalSlots;
            decimal utilizationPct = totalSlotsToday > 0 ? (decimal)bookedSlotsToday / totalSlotsToday * 100 : 0;

            busyStations.Add(new BusyStation(
                station.Id.ToString(),
                station.Name,
                bookedSlotsToday,
                totalSlotsToday,
                Math.Round(utilizationPct, 1)));
        }

        IReadOnlyList<BusyStation> sortedStations = busyStations
            .OrderByDescending(s => s.UtilizationPct)
            .Take(query.Limit)
            .ToList();

        return Result.Success(sortedStations);
    }
}
