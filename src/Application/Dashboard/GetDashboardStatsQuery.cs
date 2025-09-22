using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record DashboardStats(
    int PendingReservations,
    int ApprovedFutureReservations,
    int TotalChargingHistory);

public sealed record GetDashboardStatsQuery(string EVOwnerNIC) : IQuery<DashboardStats>;
