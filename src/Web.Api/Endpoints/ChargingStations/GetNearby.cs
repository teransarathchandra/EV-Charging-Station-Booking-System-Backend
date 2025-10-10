/*
 * -----------------------------------------------------------
 * File:     GetNearby.cs
 * Purpose:  Handles HTTP requests for retrieving nearby charging stations based on location.
 * Author:   Yethmi Gamage
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.ChargingStations.GetNearby;
using Domain.ChargingStations;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

// Sets up the endpoint for retrieving nearby locations or items

internal sealed class GetNearby : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("charging-stations/nearby", async (
            double latitude,
            double longitude,
            double radiusKm,
            IQueryHandler<GetNearbyChargingStationsQuery, IReadOnlyList<ChargingStation>> handler,
            CancellationToken cancellationToken) =>
        {
            GetNearbyChargingStationsQuery query = new(latitude, longitude, radiusKm);

            Result<IReadOnlyList<ChargingStation>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("GetNearbyChargingStations")
        .WithSummary("Get nearby charging stations")
        .WithDescription("Finds charging stations within a specified radius from given coordinates using geospatial search")
        .Produces<IReadOnlyList<ChargingStation>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .HasPermission(Permissions.ChargingStationsSearch);
    }
}
