/*
 * -----------------------------------------------------------
 * File:     GetPlaceDetailsQueryHandler.cs
 * Purpose:  Handles queries for retrieving detailed place information from Google Maps API.
 * Author:   Yethmi Gamage
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using SharedKernel;

namespace Application.Maps.GetPlaceDetails;

// Handles the query to retrieve place details using the injected Google Places service

internal sealed class GetPlaceDetailsQueryHandler(IGooglePlacesService googlePlacesService)
    : IQueryHandler<GetPlaceDetailsQuery, PlaceDetailsResponse>
{
    // Handles the GetPlaceDetailsQuery asynchronously to retrieve place details.
    public async Task<Result<PlaceDetailsResponse>> Handle(GetPlaceDetailsQuery query, CancellationToken cancellationToken)
    {
        Result<PlaceDetailsResponse> result = await googlePlacesService.GetPlaceDetailsByIdAsync(query.PlaceId);
        return result;
    }
}
