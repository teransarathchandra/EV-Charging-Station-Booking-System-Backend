using MongoDB.Bson;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Dashboard;

internal sealed class GetDailyBookingsTrendQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetDailyBookingsTrendQuery, IReadOnlyList<DailyTrendData>>
{
    public async Task<Result<IReadOnlyList<DailyTrendData>>> Handle(GetDailyBookingsTrendQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime startDate = utcNow.Date.AddDays(-query.Days);

        // Generate daily trend data
        List<DailyTrendData> trendData = new();
        
        for (int i = 0; i < query.Days; i++)
        {
            DateTime dayStart = startDate.AddDays(i);
            DateTime dayEnd = dayStart.AddDays(1);
            
            int totalBookings = await context.Bookings
                .CountAsync(b => b.CreatedDate >= dayStart && b.CreatedDate < dayEnd, cancellationToken);
                
            int completedBookings = await context.Bookings
                .CountAsync(b => b.CreatedDate >= dayStart && b.CreatedDate < dayEnd &&
                               b.Status == BookingStatus.Completed, cancellationToken);
                               
            int cancelledBookings = await context.Bookings
                .CountAsync(b => b.CreatedDate >= dayStart && b.CreatedDate < dayEnd &&
                               b.Status == BookingStatus.Cancelled, cancellationToken);

            trendData.Add(new DailyTrendData(
                dayStart.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                totalBookings,
                completedBookings,
                cancelledBookings));
        }

        return Result.Success<IReadOnlyList<DailyTrendData>>(trendData);
    }
}

internal sealed class GetAcDcDistributionQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAcDcDistributionQuery, IReadOnlyList<DistributionData>>
{
    public async Task<Result<IReadOnlyList<DistributionData>>> Handle(GetAcDcDistributionQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime startDate = utcNow.Date.AddDays(-query.Days);
        DateTime endDate = utcNow.Date.AddDays(1);

        // Get AC station IDs first
        List<ObjectId> acStationIds = await context.ChargingStations
            .Where(s => s.StationType == StationType.AC)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        // Get DC station IDs first  
        List<ObjectId> dcStationIds = await context.ChargingStations
            .Where(s => s.StationType == StationType.DC)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        // Count AC sessions
        int acSessions = await context.Bookings
            .Where(b => b.Status == BookingStatus.Completed &&
                       b.ReservationDateTime >= startDate &&
                       b.ReservationDateTime < endDate &&
                       acStationIds.Contains(b.ChargingStationId))
            .CountAsync(cancellationToken);

        // Count DC sessions
        int dcSessions = await context.Bookings
            .Where(b => b.Status == BookingStatus.Completed &&
                       b.ReservationDateTime >= startDate &&
                       b.ReservationDateTime < endDate &&
                       dcStationIds.Contains(b.ChargingStationId))
            .CountAsync(cancellationToken);

        List<DistributionData> distribution = new()
        {
            new DistributionData("AC", acSessions),
            new DistributionData("DC", dcSessions)
        };

        return Result.Success<IReadOnlyList<DistributionData>>(distribution);
    }
}

internal sealed class GetBookingStatusDistributionQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetBookingStatusDistributionQuery, IReadOnlyList<DistributionData>>
{
    public async Task<Result<IReadOnlyList<DistributionData>>> Handle(GetBookingStatusDistributionQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime todayStart = utcNow.Date;
        DateTime todayEnd = todayStart.AddDays(1);

        int pendingCount = await context.Bookings
            .CountAsync(b => b.CreatedDate >= todayStart && b.CreatedDate < todayEnd &&
                           b.Status == BookingStatus.Pending, cancellationToken);

        int approvedCount = await context.Bookings
            .CountAsync(b => b.CreatedDate >= todayStart && b.CreatedDate < todayEnd &&
                           b.Status == BookingStatus.Approved, cancellationToken);

        int inProgressCount = await context.Bookings
            .CountAsync(b => b.CreatedDate >= todayStart && b.CreatedDate < todayEnd &&
                           b.Status == BookingStatus.Approved, cancellationToken);

        int completedCount = await context.Bookings
            .CountAsync(b => b.CreatedDate >= todayStart && b.CreatedDate < todayEnd &&
                           b.Status == BookingStatus.Completed, cancellationToken);

        int cancelledCount = await context.Bookings
            .CountAsync(b => b.CreatedDate >= todayStart && b.CreatedDate < todayEnd &&
                           b.Status == BookingStatus.Cancelled, cancellationToken);

        List<DistributionData> distribution = new()
        {
            new DistributionData("Pending", pendingCount),
            new DistributionData("Approved", approvedCount),
            new DistributionData("InProgress", inProgressCount),
            new DistributionData("Completed", completedCount),
            new DistributionData("Cancelled", cancelledCount)
        };

        return Result.Success<IReadOnlyList<DistributionData>>(distribution);
    }
}

internal sealed class GetCancellationReasonsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetCancellationReasonsQuery, IReadOnlyList<DistributionData>>
{
    public async Task<Result<IReadOnlyList<DistributionData>>> Handle(GetCancellationReasonsQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime startDate = utcNow.Date.AddDays(-query.Days);
        DateTime endDate = utcNow.Date.AddDays(1);

        IReadOnlyList<DistributionData> reasonsDistribution = await context.Bookings
            .Where(b => b.Status == BookingStatus.Cancelled &&
                       b.CancelledDate >= startDate &&
                       b.CancelledDate < endDate)
            .GroupBy(b => b.CancellationReason ?? "No reason provided")
            .Select(g => new DistributionData(g.Key, g.Count()))
            .OrderByDescending(d => d.Value)
            .ToListAsync(cancellationToken);

        return Result.Success(reasonsDistribution);
    }
}