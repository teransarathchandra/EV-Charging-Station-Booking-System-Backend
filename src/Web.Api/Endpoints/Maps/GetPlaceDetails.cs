/*
 * -----------------------------------------------------------
 * File:     GetPlaceDetails.cs
 * Purpose:  Handles HTTP requests for retrieving detailed place information from Google Maps API.
 * Author:   Yethmi Gamage
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Maps.GetPlaceDetails;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Maps;

// Sets up the endpoint for retrieving place details in the application.

internal sealed class GetPlaceDetails : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("maps/places/{placeId}", async (
                string placeId,
                IQueryHandler<GetPlaceDetailsQuery, PlaceDetailsResponse> handler,
                CancellationToken cancellationToken) =>
            {
                var query = new GetPlaceDetailsQuery(placeId);
                Result<PlaceDetailsResponse> result = await handler.Handle(query, cancellationToken);
                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.Maps)
            .WithName("GetPlaceDetails")
            .WithSummary("Get place details from Google Places API")
            .Produces<PlaceDetailsResponse>()
            .Produces<Error>(400)
            .Produces(401)
            .Produces(403);
    }
}
