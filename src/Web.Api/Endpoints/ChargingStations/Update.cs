/*
 * -----------------------------------------------------------
 * File:     Update.cs
 * Purpose:  Handles HTTP requests for updating charging station information.
 * Author:   Yethmi Gamage
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.ChargingStations.Update;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

internal sealed class Update : IEndpoint
{
    public sealed record Request(
        string Name,
        string Address,
        double Latitude,
        double Longitude,
        StationType StationType,
        int TotalSlots);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("charging-stations/{id}", async (
            string id,
            Request request,
            ICommandHandler<UpdateChargingStationCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            UpdateChargingStationCommand command = new(
                objectId,
                request.Name,
                request.Address,
                request.Latitude,
                request.Longitude,
                request.StationType,
                request.TotalSlots);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("UpdateChargingStation")
        .WithSummary("Update charging station")
        .WithDescription("Updates an existing charging station's details including name, location, type, and slot capacity")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.ChargingStationsUpdate);
    }
}
