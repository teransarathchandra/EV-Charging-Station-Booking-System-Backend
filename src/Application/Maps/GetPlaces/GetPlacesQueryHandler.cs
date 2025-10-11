/*
 * -----------------------------------------------------------
 * File:     GetPlacesQueryHandler.cs
 * Purpose:  Handles queries for retrieving places from Google Maps API.
 * Author:   Yethmi Gamage
 * Date:     25-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using SharedKernel;

namespace Application.Maps.GetPlaces;

// Handles GetPlacesQuery to retrieve place autocomplete responses using IGooglePlacesService

internal sealed class GetPlacesQueryHandler(IGooglePlacesService googlePlacesService)
    : IQueryHandler<GetPlacesQuery, PlaceAutocompleteResponse>
{
    // Handles the GetPlacesQuery asynchronously and returns a Result containing PlaceAutocompleteResponse.
    public async Task<Result<PlaceAutocompleteResponse>> Handle(GetPlacesQuery query, CancellationToken cancellationToken)
    {
        Result<PlaceAutocompleteResponse> result = await googlePlacesService.GetPlacesAsync(query.Input);
        return result;
    }
}
