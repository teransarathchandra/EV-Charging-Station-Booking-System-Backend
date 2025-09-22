using Application.Abstractions.Messaging;
using Application.ChargingStations.GetAll;
using Domain.ChargingStations;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

internal sealed class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("charging-stations", async (
            IQueryHandler<GetAllChargingStationsQuery, IReadOnlyList<ChargingStation>> handler,
            CancellationToken cancellationToken) =>
        {
            GetAllChargingStationsQuery query = new();

            Result<IReadOnlyList<ChargingStation>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .HasPermission(Permissions.ChargingStationsRead);
    }
}