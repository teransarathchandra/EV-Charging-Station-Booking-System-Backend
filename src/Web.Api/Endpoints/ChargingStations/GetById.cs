/*
 * -----------------------------------------------------------
 * File:     GetById.cs
 * Purpose:  Handles HTTP requests for retrieving a charging station by ID.
 * Author:   Yethmi Gamage
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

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
        .WithName("GetChargingStationById")
        .WithSummary("Get charging station by ID")
        .WithDescription("Retrieves a specific charging station by its unique identifier")
        .Produces<ChargingStation>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.ChargingStationsRead);
    }
}
