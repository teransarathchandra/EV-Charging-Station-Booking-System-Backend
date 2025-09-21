using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Dashboard;

public sealed record DashboardStats(
    int PendingReservations,
    int ApprovedFutureReservations,
    int TotalChargingHistory);

public sealed record GetDashboardStatsQuery(ObjectId EVOwnerId) : IQuery<DashboardStats>;