/*
 * -----------------------------------------------------------
 * File:     GetStats.cs
 * Purpose:  Handles HTTP requests for retrieving charging station statistics.
 * Author:   Yethmi Gamage
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.ChargingStations.GetStats;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

// Maps the GetStats endpoint to the application's route configuration

internal sealed class GetStats : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("charging-stations/stats", async (
            IQueryHandler<GetChargingStationStatsQuery, ChargingStationStats> handler,
            CancellationToken cancellationToken) =>
        {
            GetChargingStationStatsQuery query = new();

            Result<ChargingStationStats> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("GetChargingStationStats")
        .WithSummary("Get service station statistics")
        .WithDescription("Retrieves comprehensive service station statistics including total stations, active stations, DC fast charging stations, and available time slots")
        .Produces<ChargingStationStats>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.ChargingStationsRead);
    }
}
