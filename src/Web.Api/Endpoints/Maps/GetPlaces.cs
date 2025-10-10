/*
 * -----------------------------------------------------------
 * File:     GetPlaces.cs
 * Purpose:  Handles HTTP requests for retrieving places from Google Maps API.
 * Author:   Yethmi Gamage
 * Date:     25-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Maps.GetPlaces;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Maps;

// Sets up the endpoint for retrieving places within the application

internal sealed class GetPlaces : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("maps/places", async (
                string input,
                IQueryHandler<GetPlacesQuery, PlaceAutocompleteResponse> handler,
                CancellationToken cancellationToken) =>
            {
                var query = new GetPlacesQuery(input);
                Result<PlaceAutocompleteResponse> result = await handler.Handle(query, cancellationToken);
                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.Maps)
            .WithName("GetPlaces")
            .WithSummary("Get address predictions from Google Places API")
            .Produces<PlaceAutocompleteResponse>()
            .Produces<Error>(400)
            .Produces(401)
            .Produces(403);
    }
}
