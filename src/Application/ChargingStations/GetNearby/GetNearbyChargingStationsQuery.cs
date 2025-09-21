using Application.Abstractions.Messaging;
using Domain.ChargingStations;

namespace Application.ChargingStations.GetNearby;

public sealed record GetNearbyChargingStationsQuery(
    double Latitude,
    double Longitude,
    double RadiusKm = 10) : IQuery<IReadOnlyList<ChargingStation>>;