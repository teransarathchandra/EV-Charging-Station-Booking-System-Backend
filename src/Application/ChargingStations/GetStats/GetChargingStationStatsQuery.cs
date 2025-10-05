using Application.Abstractions.Messaging;

namespace Application.ChargingStations.GetStats;

public sealed record ChargingStationStats(
    int TotalStations,
    int TotalActiveStations,
    int TotalDCFastChargingStations,
    int TotalAvailableSlots);

public sealed record GetChargingStationStatsQuery : IQuery<ChargingStationStats>;
