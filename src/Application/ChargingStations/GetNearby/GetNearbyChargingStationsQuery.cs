/*
 * -----------------------------------------------------------
 * File:     GetNearbyChargingStationsQuery.cs
 * Purpose:  Query for retrieving nearby charging stations based on location.
 * Author:   Yethmi Gamage
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.ChargingStations;

namespace Application.ChargingStations.GetNearby;

public sealed record GetNearbyChargingStationsQuery(
    double Latitude,
    double Longitude,
    double RadiusKm = 10) : IQuery<IReadOnlyList<ChargingStation>>;
