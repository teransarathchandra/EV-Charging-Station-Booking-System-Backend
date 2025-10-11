/*
 * -----------------------------------------------------------
 * File:     CreateChargingStationCommand.cs
 * Purpose:  Command for creating new charging stations.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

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
    int PricePerHour,
    ObjectId CreatedBy,
    List<DailySchedule>? Schedule)
    : ICommand<ObjectId>;
