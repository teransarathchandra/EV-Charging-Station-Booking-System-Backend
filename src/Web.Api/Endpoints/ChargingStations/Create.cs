/*
 * -----------------------------------------------------------
 * File:     Create.cs
 * Purpose:  Handles HTTP requests for creating new charging stations.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.ChargingStations.Create;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

internal sealed class Create : IEndpoint
{
    public sealed record Request(
        string Name,
        double Latitude,
        double Longitude,
        string City,
        StationType StationType,
        int TotalSlots,
        int PricePerHour,
        List<DailySchedule>? Schedule);

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("charging-stations", async (
            Request request,
            ICommandHandler<CreateChargingStationCommand, ObjectId> handler,
            IUserContext userContext,
            CancellationToken cancellationToken) =>
        {
            ObjectId createdBy = userContext.UserId;

            CreateChargingStationCommand command = new(
                request.Name,
                request.Latitude,
                request.Longitude,
                request.City,
                request.StationType,
                request.TotalSlots,
                request.PricePerHour,
                createdBy,
                request.Schedule);

            Result<ObjectId> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("CreateChargingStation")
        .WithSummary("Create a new charging station")
        .WithDescription("Creates a new charging station with location details, station type (AC/DC), and slot capacity")
        .Produces<ObjectId>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces<Error>(409)
        .HasPermission(Permissions.ChargingStationsCreate);
    }
}
