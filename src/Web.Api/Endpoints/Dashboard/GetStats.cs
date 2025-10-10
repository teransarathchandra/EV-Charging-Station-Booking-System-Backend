/*
 * -----------------------------------------------------------
 * File:     GetStats.cs
 * Purpose:  Handles HTTP requests for retrieving dashboard statistics.
 * Author:   Teran Sarathchandra
 * Date:     29-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Dashboard;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Dashboard;

// Sets up the endpoint to retrieve statistical data

internal sealed class GetStats : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/stats/{evOwnerNIC}", async (
            string evOwnerNIC,
            IQueryHandler<GetDashboardStatsQuery, DashboardStats> handler,
            CancellationToken cancellationToken) =>
        {
            GetDashboardStatsQuery query = new(evOwnerNIC);

            Result<DashboardStats> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetDashboardStats")
        .WithSummary("Get dashboard statistics")
        .WithDescription("Retrieves comprehensive dashboard statistics for an EV owner including booking counts, usage metrics, and performance data")
        .Produces<DashboardStats>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.DashboardPersonal);
    }
}
