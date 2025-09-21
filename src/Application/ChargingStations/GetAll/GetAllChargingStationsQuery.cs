using Application.Abstractions.Messaging;
using Domain.ChargingStations;

namespace Application.ChargingStations.GetAll;

public sealed record GetAllChargingStationsQuery : IQuery<IReadOnlyList<ChargingStation>>;