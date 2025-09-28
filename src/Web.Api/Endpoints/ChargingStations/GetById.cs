using Application.Abstractions.Messaging;
using Application.ChargingStations.GetById;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("charging-stations/{id}", async (
            string id,
            IQueryHandler<GetChargingStationByIdQuery, ChargingStation> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            GetChargingStationByIdQuery query = new(objectId);

            Result<ChargingStation> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .HasPermission(Permissions.ChargingStationsRead);
    }
}