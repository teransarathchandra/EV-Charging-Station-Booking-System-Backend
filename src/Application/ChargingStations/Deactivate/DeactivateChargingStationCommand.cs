using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.ChargingStations.Deactivate;

public sealed record DeactivateChargingStationCommand(ObjectId Id) : ICommand;