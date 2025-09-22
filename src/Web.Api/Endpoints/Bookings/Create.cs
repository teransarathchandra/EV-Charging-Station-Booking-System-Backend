using Application.Abstractions.Messaging;
using Application.Bookings.Create;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

internal sealed class Create : IEndpoint
{
    public sealed record Request(
        string EVOwnerId,
        string ChargingStationId,
        DateTime ReservationDateTime);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("bookings", async (
            Request request,
            ICommandHandler<CreateBookingCommand, ObjectId> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(request.EVOwnerId, out ObjectId evOwnerId))
            {
                return Results.BadRequest("Invalid EVOwnerId format");
            }

            if (!ObjectId.TryParse(request.ChargingStationId, out ObjectId chargingStationId))
            {
                return Results.BadRequest("Invalid ChargingStationId format");
            }

            CreateBookingCommand command = new(
                evOwnerId,
                chargingStationId,
                request.ReservationDateTime);

            Result<ObjectId> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .HasPermission(Permissions.BookingsCreate);
    }
}