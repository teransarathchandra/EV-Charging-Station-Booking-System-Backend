using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Dashboard;

internal sealed class GetTopBusiestStationsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetTopBusiestStationsQuery, IReadOnlyList<BusyStation>>
{
    public async Task<Result<IReadOnlyList<BusyStation>>> Handle(GetTopBusiestStationsQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime todayStart = utcNow.Date;
        DateTime todayEnd = todayStart.AddDays(1);

        // Get stations with their booking counts for today
        List<BusyStation> busyStations = new();

        IReadOnlyList<Domain.ChargingStations.ChargingStation> stations = await context.ChargingStations
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);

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