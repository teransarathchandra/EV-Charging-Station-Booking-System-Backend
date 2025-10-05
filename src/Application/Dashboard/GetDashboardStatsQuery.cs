using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record DashboardStats(
    int PendingReservations,
    int ApprovedFutureReservations,
    int TotalChargingHistory);

public sealed record GetDashboardStatsQuery(string EVOwnerNIC) : IQuery<DashboardStats>;

public sealed record AdminStats(
    int TotalEVOwners,
    int TotalActiveChargingStations,
    int TodaysBookings,
    decimal TotalRevenueThisMonth);

public sealed record GetAdminStatsQuery : IQuery<AdminStats>;
