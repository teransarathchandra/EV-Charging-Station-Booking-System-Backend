/*
 * -----------------------------------------------------------
 * File:     Activate.cs
 * Purpose:  Handles HTTP requests for activating charging stations.
 * Author:   Yethmi Gamage
 * Date:     16-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.ChargingStations.Activate;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

internal sealed class Activate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("charging-stations/{id}/activate", async (
            string id,
            ICommandHandler<ActivateChargingStationCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            ActivateChargingStationCommand command = new(objectId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("ActivateChargingStation")
        .WithSummary("Activate charging station")
        .WithDescription("Reactivates a charging station, allowing it to accept new bookings")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.ChargingStationsActivate);
    }
}
