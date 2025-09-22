using Application.Abstractions.Messaging;
using Application.Dashboard;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Dashboard;

internal sealed class GetStats : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/dashboard/stats/{evOwnerNIC}", async (
            string evOwnerNIC,
            IQueryHandler<GetDashboardStatsQuery, DashboardStats> handler,
            CancellationToken cancellationToken) =>
        {
            GetDashboardStatsQuery query = new(evOwnerNIC);

            Result<DashboardStats> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .HasPermission(Permissions.DashboardPersonal);
    }
}