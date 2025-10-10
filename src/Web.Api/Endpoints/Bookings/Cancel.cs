/*
 * -----------------------------------------------------------
 * File:     Cancel.cs
 * Purpose:  Handles HTTP requests for cancelling booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Bookings.Cancel;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

internal sealed class Cancel : IEndpoint
{
    public sealed record Request(string CancellationReason);

    // Sets up route mappings for application endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Handles POST request to cancel a booking with specified ID, parsing the ID and processing the cancellation.
        app.MapPost("bookings/{id}/cancel", async (
            string id,
            Request request,
            ICommandHandler<CancelBookingCommand> handler,
            IUserContext userContext,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            // Checks if the CancellationReason in the request is null, empty, or whitespace.
            }

            if (string.IsNullOrWhiteSpace(request.CancellationReason))
            {
                return Results.BadRequest("Cancellation reason is required");
            }

            ObjectId? cancelledByObjectId = userContext.IsAdminUser ? userContext.UserId : null;

            CancelBookingCommand command = new(objectId, cancelledByObjectId, request.CancellationReason);

            Result result = await handler.Handle(command, cancellationToken);

            // Returns the result of the Match method's first function when the match is successful

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("CancelBooking")
        .WithSummary("Cancel a booking")
        .WithDescription("Cancels an existing booking reservation with a reason, changing status to cancelled and freeing the time slot")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsCancel);
    }
}
