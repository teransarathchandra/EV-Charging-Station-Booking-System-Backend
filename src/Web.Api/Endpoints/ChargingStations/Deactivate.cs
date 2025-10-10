/*
 * -----------------------------------------------------------
 * File:     Deactivate.cs
 * Purpose:  Handles HTTP requests for deactivating charging stations.
 * Author:   Yethmi Gamage
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.ChargingStations.Deactivate;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

// Maps the deactivation endpoint to the application's route builder

internal sealed class Deactivate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Handles HTTP DELETE request to deactivate a charging station by ID asynchronously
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

            // Returns the matched result or executes the provided lambda if no match is found

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("DeactivateChargingStation")
        .WithSummary("Deactivate charging station")
        .WithDescription("Deactivates a charging station, preventing new bookings while preserving existing reservations")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .Produces<Error>(409)
        .HasPermission(Permissions.ChargingStationsDeactivate);
    }
}
