/*
 * -----------------------------------------------------------
 * File:     Complete.cs
 * Purpose:  Handles HTTP requests for completing booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Bookings.Complete;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

// Sets up the endpoint for completion-related routes in the application.

internal sealed class Complete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Handles HTTP POST request to complete a booking with the specified ID.
        app.MapPost("bookings/{id}/complete", async (
            string id,
            ICommandHandler<CompleteBookingCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            CompleteBookingCommand command = new(objectId);

            Result result = await handler.Handle(command, cancellationToken);

            // Returns the value from the Match method when the pattern matches successfully

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("CompleteBooking")
        .WithSummary("Complete a booking")
        .WithDescription("Completes an approved booking reservation, changing status from approved to completed")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsComplete);
    }
}
