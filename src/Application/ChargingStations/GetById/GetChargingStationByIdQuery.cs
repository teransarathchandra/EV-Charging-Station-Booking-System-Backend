using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;

namespace Application.ChargingStations.GetById;

public sealed record GetChargingStationByIdQuery(ObjectId Id) : IQuery<ChargingStation>;