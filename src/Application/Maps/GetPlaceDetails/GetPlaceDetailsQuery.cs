/*
 * -----------------------------------------------------------
 * File:     GetPlaceDetailsQuery.cs
 * Purpose:  Query for retrieving detailed place information from Google Maps API.
 * Author:   Yethmi Gamage
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Abstractions.Services;

namespace Application.Maps.GetPlaceDetails;

public sealed record GetPlaceDetailsQuery(string PlaceId) : IQuery<PlaceDetailsResponse>;
