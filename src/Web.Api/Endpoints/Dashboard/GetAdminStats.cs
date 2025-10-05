using Application.Abstractions.Messaging;
using Application.Dashboard;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Dashboard;

internal sealed class GetAdminStats : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/dashboard/admin/stats", async (
            IQueryHandler<GetAdminStatsQuery, AdminStats> handler,
            CancellationToken cancellationToken) =>
        {
            GetAdminStatsQuery query = new();

            Result<AdminStats> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .WithName("GetAdminStats")
        .WithSummary("Get administrative statistics")
        .WithDescription("Retrieves comprehensive administrative statistics including total EV owners, active charging stations, today's bookings, and monthly revenue")
        .Produces<AdminStats>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(500)
        .HasPermission(Permissions.DashboardAdmin);
    }
}
