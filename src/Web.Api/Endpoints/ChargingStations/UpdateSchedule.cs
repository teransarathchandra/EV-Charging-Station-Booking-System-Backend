/*
 * -----------------------------------------------------------
 * File:     UpdateSchedule.cs
 * Purpose:  HTTP endpoint to update operating schedule for a charging station.
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.ChargingStations.UpdateSchedule;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Infrastructure;
using Web.Api.Extensions;

namespace Web.Api.Endpoints.ChargingStations;

internal sealed class UpdateSchedule : IEndpoint
{
    public sealed record Request(List<DailySchedule> Schedule);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("charging-stations/{id}/schedule", async (
            string id,
            Request request,
            ICommandHandler<UpdateChargingStationScheduleCommand> handler,
            IQueryHandler<Application.ChargingStations.GetById.GetChargingStationByIdQuery, Domain.ChargingStations.ChargingStation> getByIdHandler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            if (request?.Schedule is null || request.Schedule.Count == 0)
            {
                return Results.BadRequest("Schedule is required and cannot be empty");
            }

            UpdateChargingStationScheduleCommand command = new(objectId, request.Schedule);

            Result result = await handler.Handle(command, cancellationToken);
            if (result.IsSuccess)
            {
                Application.ChargingStations.GetById.GetChargingStationByIdQuery query = new(objectId);
                Result<ChargingStation> stationResult = await getByIdHandler.Handle(query, cancellationToken);
                return stationResult.Match(Results.Ok, CustomResults.Problem);
            }
            return CustomResults.Problem(result);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("UpdateChargingStationSchedule")
        .WithSummary("Update charging station schedule")
        .WithDescription("Updates the weekly operating schedule for the specified charging station")
        .Produces<Domain.ChargingStations.ChargingStation>(200)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.ChargingStationsUpdate);
    }
}
