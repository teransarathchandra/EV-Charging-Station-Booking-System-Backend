using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;

namespace Application.ChargingStations.Update;

public sealed record UpdateChargingStationCommand(
    ObjectId Id,
    string Name,
    string Address,
    double Latitude,
    double Longitude,
    StationType StationType,
    int TotalSlots)
    : ICommand;