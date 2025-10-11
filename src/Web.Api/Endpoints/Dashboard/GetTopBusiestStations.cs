/*
 * -----------------------------------------------------------
 * File:     GetTopBusiestStations.cs
 * Purpose:  Handles HTTP requests for retrieving top busiest charging stations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Dashboard;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Dashboard;

// Sets up the endpoint to retrieve the top busiest stations in the application

internal sealed class GetTopBusiestStations : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/stations/top-busiest", async (
            IQueryHandler<GetTopBusiestStationsQuery, IReadOnlyList<BusyStation>> handler,
            int limit = 5,
            CancellationToken cancellationToken = default) =>
        {
            GetTopBusiestStationsQuery query = new(limit);

            Result<IReadOnlyList<BusyStation>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetTopBusiestStations")
        .WithSummary("Get top busiest charging stations")
        .WithDescription("Retrieves the most utilized charging stations for today ranked by utilization percentage")
        .Produces<IReadOnlyList<BusyStation>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.DashboardOperational);
    }
}
