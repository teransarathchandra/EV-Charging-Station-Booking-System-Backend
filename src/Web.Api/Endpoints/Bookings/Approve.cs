/*
 * -----------------------------------------------------------
 * File:     Approve.cs
 * Purpose:  Handles HTTP requests for approving booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     22-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Bookings.Approve;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

// Sets up the endpoint for approval-related routes in the application.

internal sealed class Approve : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Handles HTTP POST request to approve a booking with the specified ID.
        app.MapPost("bookings/{id}/approve", async (
            string id,
            ICommandHandler<ApproveBookingCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            ApproveBookingCommand command = new(objectId);

            Result result = await handler.Handle(command, cancellationToken);

            // Returns the value from the Match method when the pattern matches successfully

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("ApproveBooking")
        .WithSummary("Approve a booking")
        .WithDescription("Approves a pending booking reservation, changing status from pending to approved")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsApprove);
    }
}
