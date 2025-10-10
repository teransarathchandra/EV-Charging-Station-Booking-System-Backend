/*
 * -----------------------------------------------------------
 * File:     GetDashboardRecentQueryHandler.cs
 * Purpose:  Handles queries for retrieving recent dashboard activities.
 * Author:   Teran Sarathchandra
 * Date:     24-SEP-2025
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

internal sealed class GetDashboardRecentQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetDashboardRecentQuery, DashboardRecent>
{
    public async Task<Result<DashboardRecent>> Handle(GetDashboardRecentQuery query, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime twoHoursFromNow = utcNow.AddHours(2);
        
        // Get assigned station IDs for Station Operators
        List<ObjectId> assignedStationIds = userContext.IsStationOperator 
            ? await userContext.GetAssignedStationIdsAsync() 
            : [];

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
        IQueryable<Booking> latestBookingsQuery = context.Bookings
            .OrderByDescending(b => b.CreatedDate);

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            latestBookingsQuery = latestBookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
        }

        List<Booking> latestBookingEntities = await latestBookingsQuery
            .Take(query.Limit)
            .ToListAsync(cancellationToken);

        // Get station names separately
        var stationIds = latestBookingEntities.Select(b => b.ChargingStationId).Distinct().ToList();
        Dictionary<ObjectId, string> stationNames = await context.ChargingStations
            .Where(s => stationIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        // Get customer names separately
        var evOwnerNics = latestBookingEntities.Select(b => b.EVOwnerNIC).Distinct().ToList();
        Dictionary<string, string> evOwnerNames = await context.EVOwners
            .Where(evo => evOwnerNics.Contains(evo.NIC))
            .ToDictionaryAsync(evo => evo.NIC, evo => $"{evo.FirstName} {evo.LastName}", cancellationToken);

        IReadOnlyList<RecentBooking> latestBookings = latestBookingEntities
            .Select(booking => new RecentBooking(
                booking.Id.ToString(),
                booking.EVOwnerNIC,
                evOwnerNames.GetValueOrDefault(booking.EVOwnerNIC, "Unknown Customer"),
                booking.ChargingStationId.ToString(),
                stationNames.GetValueOrDefault(booking.ChargingStationId, "Unknown Station"),
                booking.Status.ToString(),
                booking.ReservationDateTime,
                booking.CreatedDate))
            .ToList();

        // Recent Completed Sessions (last 5) - Simplified to avoid complex join projection
        IQueryable<Booking> completedBookingsQuery = context.Bookings
            .Where(b => b.Status == BookingStatus.Completed)
            .OrderByDescending(b => b.UpdatedDate);

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            completedBookingsQuery = completedBookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
        }

        List<Booking> completedBookingEntities = await completedBookingsQuery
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
        IQueryable<Booking> cancelledBookingsQuery = context.Bookings
            .Where(b => b.Status == BookingStatus.Cancelled)
            .OrderByDescending(b => b.CancelledDate);

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            cancelledBookingsQuery = cancelledBookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
        }

        List<Booking> cancelledBookingEntities = await cancelledBookingsQuery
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
        IQueryable<Booking> pendingBookingsQuery = context.Bookings
            .Where(b => b.Status == BookingStatus.Pending)
            .OrderBy(b => b.CreatedDate);

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            pendingBookingsQuery = pendingBookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
        }

        List<Booking> pendingBookingEntities = await pendingBookingsQuery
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
        IQueryable<Booking> urgentBookingsQuery = context.Bookings
            .Where(b => b.Status == BookingStatus.Pending &&
                       b.ReservationDateTime >= utcNow &&
                       b.ReservationDateTime <= twoHoursFromNow)
            .OrderBy(b => b.ReservationDateTime);

        // Apply station filtering for Station Operators
        if (userContext.IsStationOperator && assignedStationIds.Count > 0)
        {
            urgentBookingsQuery = urgentBookingsQuery.Where(b => assignedStationIds.Contains(b.ChargingStationId));
        }

        List<Booking> urgentBookingEntities = await urgentBookingsQuery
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
