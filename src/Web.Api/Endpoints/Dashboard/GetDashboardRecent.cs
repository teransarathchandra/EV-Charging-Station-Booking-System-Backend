/*
 * -----------------------------------------------------------
 * File:     GetDashboardRecent.cs
 * Purpose:  Handles HTTP requests for retrieving recent dashboard activities.
 * Author:   Teran Sarathchandra
 * Date:     24-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Dashboard;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Dashboard;

// Maps the endpoint for retrieving recent dashboard data

internal sealed class GetDashboardRecent : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/recent", async (
            IQueryHandler<GetDashboardRecentQuery, DashboardRecent> handler,
            int limit = 5,
            CancellationToken cancellationToken = default) =>
        {
            GetDashboardRecentQuery query = new(limit);

            Result<DashboardRecent> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetDashboardRecent")
        .WithSummary("Get recent dashboard activities")
        .WithDescription("Retrieves recent activities including EV owner registrations, bookings, sessions, cancellations, and pending items")
        .Produces<DashboardRecent>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.DashboardOperational);
    }
}
