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
        string Address,
        double Latitude,
        double Longitude,
        StationType StationType,
        int TotalSlots,
        string CreatedBy);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("charging-stations", async (
            Request request,
            ICommandHandler<CreateChargingStationCommand, ObjectId> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(request.CreatedBy, out ObjectId createdBy))
            {
                return Results.BadRequest("Invalid CreatedBy format");
            }

            CreateChargingStationCommand command = new(
                request.Name,
                request.Address,
                request.Latitude,
                request.Longitude,
                request.StationType,
                request.TotalSlots,
                createdBy);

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