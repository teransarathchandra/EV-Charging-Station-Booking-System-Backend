using Application.Abstractions.Messaging;
using Application.Dashboard;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Dashboard;

internal sealed class GetStats : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/stats/{evOwnerId}", async (
            string evOwnerId,
            IQueryHandler<GetDashboardStatsQuery, DashboardStats> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(evOwnerId, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid EVOwnerId format");
            }

            GetDashboardStatsQuery query = new(objectId);

            Result<DashboardStats> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags("Dashboard")
        .HasPermission(Permissions.DashboardPersonal);
    }
}