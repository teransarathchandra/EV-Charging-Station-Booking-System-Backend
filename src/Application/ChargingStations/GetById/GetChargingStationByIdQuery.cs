/*
 * -----------------------------------------------------------
 * File:     GetChargingStationByIdQuery.cs
 * Purpose:  Query for retrieving a charging station by ID.
 * Author:   Yethmi Gamage
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;

namespace Application.ChargingStations.GetById;

public sealed record GetChargingStationByIdQuery(ObjectId Id) : IQuery<ChargingStation>;
