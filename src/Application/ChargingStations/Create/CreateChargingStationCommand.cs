using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;

namespace Application.ChargingStations.Create;

public sealed record CreateChargingStationCommand(
    string Name,
    double Latitude,
    double Longitude,
    string City,
    StationType StationType,
    int TotalSlots,
    decimal PricePerHour,
    ObjectId CreatedBy)
    : ICommand<ObjectId>;