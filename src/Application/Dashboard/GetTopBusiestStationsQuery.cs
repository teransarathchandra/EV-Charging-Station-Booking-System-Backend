using Application.Abstractions.Messaging;

namespace Application.Dashboard;

public sealed record BusyStation(
    string StationId,
    string StationName,
    int BookedSlotsToday,
    int TotalSlotsToday,
    decimal UtilizationPct);

public sealed record GetTopBusiestStationsQuery(int Limit = 5) : IQuery<IReadOnlyList<BusyStation>>;