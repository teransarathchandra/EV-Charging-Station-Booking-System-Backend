using Application.Abstractions.Messaging;
using Application.ChargingStations.GetNearby;
using Domain.ChargingStations;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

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
        .HasPermission(Permissions.ChargingStationsSearch);
    }
}