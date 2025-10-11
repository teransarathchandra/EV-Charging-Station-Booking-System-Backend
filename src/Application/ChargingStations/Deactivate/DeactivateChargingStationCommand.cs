/*
 * -----------------------------------------------------------
 * File:     DeactivateChargingStationCommand.cs
 * Purpose:  Command for deactivating charging stations.
 * Author:   Yethmi Gamage
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.ChargingStations.Deactivate;

public sealed record DeactivateChargingStationCommand(ObjectId Id) : ICommand;
