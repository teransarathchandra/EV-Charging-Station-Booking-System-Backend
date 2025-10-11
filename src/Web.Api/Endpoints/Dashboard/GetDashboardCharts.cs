/*
 * -----------------------------------------------------------
 * File:     GetDashboardCharts.cs
 * Purpose:  Handles HTTP requests for retrieving dashboard chart data.
 * Author:   Teran Sarathchandra
 * Date:     06-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Dashboard;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Dashboard;

// Sets up the endpoint for retrieving daily bookings trend data

internal sealed class GetDailyBookingsTrend : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/trend/daily", async (
            IQueryHandler<GetDailyBookingsTrendQuery, IReadOnlyList<DailyTrendData>> handler,
            int days = 14,
            CancellationToken cancellationToken = default) =>
        {
            GetDailyBookingsTrendQuery query = new(days);

            Result<IReadOnlyList<DailyTrendData>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetDailyBookingsTrend")
        .WithSummary("Get daily bookings trend")
        .WithDescription("Retrieves daily booking statistics including total, completed, and cancelled bookings over a specified period")
        .Produces<IReadOnlyList<DailyTrendData>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.DashboardAnalytics);
    // Maps the GetAcDcDistribution endpoint to the application's route configuration
    }
}

internal sealed class GetAcDcDistribution : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/distribution/acdc", async (
            IQueryHandler<GetAcDcDistributionQuery, IReadOnlyList<DistributionData>> handler,
            int days = 7,
            CancellationToken cancellationToken = default) =>
        {
            GetAcDcDistributionQuery query = new(days);

            Result<IReadOnlyList<DistributionData>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetAcDcDistribution")
        .WithSummary("Get AC vs DC charging sessions distribution")
        .WithDescription("Shows the distribution of completed charging sessions by station type (AC vs DC) over a specified period")
        .Produces<IReadOnlyList<DistributionData>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.DashboardAnalytics);
    // Defines an endpoint for retrieving booking status distribution data
    }
}

internal sealed class GetBookingStatusDistribution : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/distribution/status", async (
            IQueryHandler<GetBookingStatusDistributionQuery, IReadOnlyList<DistributionData>> handler,
            CancellationToken cancellationToken = default) =>
        {
            GetBookingStatusDistributionQuery query = new();

            Result<IReadOnlyList<DistributionData>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetBookingStatusDistribution")
        .WithSummary("Get booking status distribution for today")
        .WithDescription("Shows the distribution of booking statuses (Pending, Approved, Completed, Cancelled) for today")
        .Produces<IReadOnlyList<DistributionData>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.DashboardOperational);
    // Defines an endpoint for retrieving cancellation reasons in the application
    }
}

internal sealed class GetCancellationReasons : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/distribution/cancellations", async (
            IQueryHandler<GetCancellationReasonsQuery, IReadOnlyList<DistributionData>> handler,
            int days = 30,
            CancellationToken cancellationToken = default) =>
        {
            GetCancellationReasonsQuery query = new(days);

            Result<IReadOnlyList<DistributionData>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetCancellationReasons")
        .WithSummary("Get cancellation reasons distribution")
        .WithDescription("Shows the distribution of booking cancellation reasons over a specified period")
        .Produces<IReadOnlyList<DistributionData>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.DashboardAnalytics);
    }
}
