using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.Dashboard;

internal sealed class GetDashboardRecentQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetDashboardRecentQuery, DashboardRecent>
{
    public async Task<Result<DashboardRecent>> Handle(GetDashboardRecentQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime twoHoursFromNow = utcNow.AddHours(2);
        
        // Recent EV Owners (last 5 registered) - Using AsEnumerable for string concatenation
        IReadOnlyList<RecentEvOwner> recentEvOwners = (await context.EVOwners
            .OrderByDescending(ev => ev.CreatedDate)
            .Take(query.Limit)
            .ToListAsync(cancellationToken))
            .Select(ev => new RecentEvOwner(
                ev.NIC,
                ev.NIC,
                $"{ev.FirstName} {ev.LastName}",
                ev.Email,
                ev.PhoneNumber,
                ev.CreatedDate))
            .ToList();

        // Latest Bookings (last 5 created) - Simplified to avoid complex join projection
        List<Booking> latestBookingEntities = await context.Bookings
            .OrderByDescending(b => b.CreatedDate)
            .Take(query.Limit)
            .ToListAsync(cancellationToken);

        // Get station names separately
        var stationIds = latestBookingEntities.Select(b => b.ChargingStationId).Distinct().ToList();
        Dictionary<ObjectId, string> stationNames = await context.ChargingStations
            .Where(s => stationIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        IReadOnlyList<RecentBooking> latestBookings = latestBookingEntities
            .Select(booking => new RecentBooking(
                booking.Id.ToString(),
                booking.EVOwnerNIC,
                booking.ChargingStationId.ToString(),
                stationNames.GetValueOrDefault(booking.ChargingStationId, "Unknown Station"),
                booking.Status.ToString(),
                booking.ReservationDateTime,
                booking.CreatedDate))
            .ToList();

        // Recent Completed Sessions (last 5) - Simplified to avoid complex join projection
        List<Booking> completedBookingEntities = await context.Bookings
            .Where(b => b.Status == BookingStatus.Completed)
            .OrderByDescending(b => b.UpdatedDate)
            .Take(query.Limit)
            .ToListAsync(cancellationToken);

        // Get station names for completed sessions
        var completedStationIds = completedBookingEntities.Select(b => b.ChargingStationId).Distinct().ToList();
        Dictionary<ObjectId, string> completedStationNames = await context.ChargingStations
            .Where(s => completedStationIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        IReadOnlyList<RecentSession> completedSessions = completedBookingEntities
            .Select(booking => new RecentSession(
                booking.Id.ToString(),
                booking.EVOwnerNIC,
                booking.ChargingStationId.ToString(),
                completedStationNames.GetValueOrDefault(booking.ChargingStationId, "Unknown Station"),
                booking.ReservationDateTime,
                booking.UpdatedDate ?? booking.CreatedDate,
                (int)((booking.UpdatedDate ?? booking.CreatedDate) - booking.ReservationDateTime).TotalMinutes))
            .ToList();

        // Recent Cancellations (last 5) - Simplified to avoid complex join projection
        List<Booking> cancelledBookingEntities = await context.Bookings
            .Where(b => b.Status == BookingStatus.Cancelled)
            .OrderByDescending(b => b.CancelledDate)
            .Take(query.Limit)
            .ToListAsync(cancellationToken);

        // Get station names for cancellations
        var cancelledStationIds = cancelledBookingEntities.Select(b => b.ChargingStationId).Distinct().ToList();
        Dictionary<ObjectId, string> cancelledStationNames = await context.ChargingStations
            .Where(s => cancelledStationIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        IReadOnlyList<RecentCancellation> cancellations = cancelledBookingEntities
            .Select(booking => new RecentCancellation(
                booking.Id.ToString(),
                booking.EVOwnerNIC,
                booking.ChargingStationId.ToString(),
                cancelledStationNames.GetValueOrDefault(booking.ChargingStationId, "Unknown Station"),
                booking.CancelledDate ?? booking.UpdatedDate ?? booking.CreatedDate,
                booking.CancellationReason ?? "User cancellation"))
            .ToList();

        // Pending Approvals (oldest first) - Simplified to avoid complex join projection
        List<Booking> pendingBookingEntities = await context.Bookings
            .Where(b => b.Status == BookingStatus.Pending)
            .OrderBy(b => b.CreatedDate)
            .Take(query.Limit)
            .ToListAsync(cancellationToken);

        // Get station names for pending approvals
        var pendingStationIds = pendingBookingEntities.Select(b => b.ChargingStationId).Distinct().ToList();
        Dictionary<ObjectId, string> pendingStationNames = await context.ChargingStations
            .Where(s => pendingStationIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        IReadOnlyList<PendingApproval> pendingApprovals = pendingBookingEntities
            .Select(booking => new PendingApproval(
                booking.Id.ToString(),
                booking.EVOwnerNIC,
                pendingStationNames.GetValueOrDefault(booking.ChargingStationId, "Unknown Station"),
                booking.ReservationDateTime,
                booking.CreatedDate,
                (int)(utcNow - booking.CreatedDate).TotalMinutes))
            .ToList();

        // Urgent Pending (starting within 2 hours and still pending) - Simplified to avoid complex join projection
        List<Booking> urgentBookingEntities = await context.Bookings
            .Where(b => b.Status == BookingStatus.Pending &&
                       b.ReservationDateTime >= utcNow &&
                       b.ReservationDateTime <= twoHoursFromNow)
            .OrderBy(b => b.ReservationDateTime)
            .Take(query.Limit)
            .ToListAsync(cancellationToken);

        // Get station names for urgent pending
        var urgentStationIds = urgentBookingEntities.Select(b => b.ChargingStationId).Distinct().ToList();
        Dictionary<ObjectId, string> urgentStationNames = await context.ChargingStations
            .Where(s => urgentStationIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        IReadOnlyList<UrgentPending> urgentPending = urgentBookingEntities
            .Select(booking => new UrgentPending(
                booking.Id.ToString(),
                booking.EVOwnerNIC,
                urgentStationNames.GetValueOrDefault(booking.ChargingStationId, "Unknown Station"),
                booking.ReservationDateTime,
                (int)(booking.ReservationDateTime - utcNow).TotalMinutes))
            .ToList();

        DashboardRecent result = new(
            recentEvOwners,
            latestBookings,
            completedSessions,
            cancellations,
            pendingApprovals,
            urgentPending);

        return result;
    }
}