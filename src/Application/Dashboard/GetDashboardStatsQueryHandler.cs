using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Dashboard;

internal sealed class GetDashboardStatsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetDashboardStatsQuery, DashboardStats>
{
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