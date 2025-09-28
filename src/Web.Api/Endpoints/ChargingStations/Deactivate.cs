using Application.Abstractions.Messaging;
using Application.ChargingStations.Deactivate;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

internal sealed class Deactivate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("charging-stations/{id}", async (
            string id,
            ICommandHandler<DeactivateChargingStationCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            DeactivateChargingStationCommand command = new(objectId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .HasPermission(Permissions.ChargingStationsDeactivate);
    }
}