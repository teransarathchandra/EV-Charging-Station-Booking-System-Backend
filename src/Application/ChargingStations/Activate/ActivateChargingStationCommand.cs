/*
 * -----------------------------------------------------------
 * File:     ActivateChargingStationCommand.cs
 * Purpose:  Command for activating charging stations.
 * Author:   Yethmi Gamage
 * Date:     16-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.ChargingStations.Activate;

public sealed record ActivateChargingStationCommand(ObjectId Id) : ICommand;
