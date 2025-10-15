/*
 * -----------------------------------------------------------
 * File:     UpdateChargingStationCommand.cs
 * Purpose:  Command for updating charging station information.
 * Author:   Yethmi Gamage
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;

namespace Application.ChargingStations.Update;

public sealed record UpdateChargingStationCommand(
    ObjectId Id,
    string Name,
    string Address,
    string City,
    double Latitude,
    double Longitude,
    StationType StationType,
    int TotalSlots,
    int PricePerHour,
    bool IsActive)
    : ICommand;
