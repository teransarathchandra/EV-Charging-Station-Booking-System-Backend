/*
 * -----------------------------------------------------------
 * File:     Create.cs
 * Purpose:  Handles HTTP requests for creating new charging station bookings.
 * Author:   Teran Sarathchandra
 * Date:     21-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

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
        string EVOwnerNIC,
        string ChargingStationId,
        DateTime ReservationDateTime,
        int PhysicalSlot,
        int DurationMinutes);

    // Sets up route mappings for application endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Handles HTTP POST request to create a new booking, parsing the ChargingStationId from the request.
        app.MapPost("bookings", async (
            Request request,
            ICommandHandler<CreateBookingCommand, ObjectId> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(request.ChargingStationId, out ObjectId chargingStationId))
            {
                return Results.BadRequest("Invalid ChargingStationId format");
            }

            CreateBookingCommand command = new(
                request.EVOwnerNIC,
                chargingStationId,
                request.ReservationDateTime,
                request.PhysicalSlot,
                request.DurationMinutes);

            Result<ObjectId> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("CreateBooking")
        .WithSummary("Create a new booking")
        .WithDescription("Creates a new charging station booking reservation with EV owner NIC and station ID")
        .Produces<ObjectId>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsCreate);
    }
}
