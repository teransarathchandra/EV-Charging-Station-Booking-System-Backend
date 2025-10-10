/*
 * -----------------------------------------------------------
 * File:     GetDashboardRecentQuery.cs
 * Purpose:  Query for retrieving recent dashboard activities.
 * Author:   Teran Sarathchandra
 * Date:     24-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record RecentEvOwner(
    string Id,
    string Nic,
    string Name,
    string Email,
    string Phone,
    DateTime CreatedAtUtc);

public sealed record RecentBooking(
    string Id,
    string OwnerNic,
    string OwnerName,
    string StationId,
    string StationName,
    string Status,
    DateTime ReservationDateTimeUtc,
    DateTime CreatedAtUtc);

public sealed record RecentSession(
    string BookingId,
    string OwnerNic,
    string StationId,
    string StationName,
    DateTime StartedAtUtc,
    DateTime CompletedAtUtc,
    int DurationMinutes);

public sealed record RecentCancellation(
    string BookingId,
    string OwnerNic,
    string StationId,
    string StationName,
    DateTime CancelledAtUtc,
    string Reason);

public sealed record PendingApproval(
    string Id,
    string OwnerNic,
    string StationName,
    DateTime ReservationDateTimeUtc,
    DateTime CreatedAtUtc,
    int PendingMinutes);

public sealed record UrgentPending(
    string Id,
    string OwnerNic,
    string StationName,
    DateTime ReservationDateTimeUtc,
    int MinutesUntilStart);

public sealed record DashboardRecent(
    IReadOnlyList<RecentEvOwner> RecentEvOwners,
    IReadOnlyList<RecentBooking> LatestBookings,
    IReadOnlyList<RecentSession> CompletedSessions,
    IReadOnlyList<RecentCancellation> Cancellations,
    IReadOnlyList<PendingApproval> PendingApprovals,
    IReadOnlyList<UrgentPending> UrgentPending);

public sealed record GetDashboardRecentQuery(int Limit = 5) : IQuery<DashboardRecent>;
