/*
 * -----------------------------------------------------------
 * File:     GetPlacesQuery.cs
 * Purpose:  Query for retrieving places from Google Maps API.
 * Author:   Yethmi Gamage
 * Date:     25-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Abstractions.Services;

namespace Application.Maps.GetPlaces;

public sealed record GetPlacesQuery(string Input) : IQuery<PlaceAutocompleteResponse>;
