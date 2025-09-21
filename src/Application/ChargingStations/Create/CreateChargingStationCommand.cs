using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;

namespace Application.ChargingStations.Create;

public sealed record CreateChargingStationCommand(
    string Name,
    string Address,
    double Latitude,
    double Longitude,
    StationType StationType,
    int TotalSlots,
    ObjectId CreatedBy)
    : ICommand<ObjectId>;