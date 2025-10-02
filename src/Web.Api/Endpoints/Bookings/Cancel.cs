using Application.Abstractions.Messaging;
using Application.Bookings.Cancel;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

internal sealed class Cancel : IEndpoint
{
    public sealed record Request(string CancelledBy);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("bookings/{id}/cancel", async (
            string id,
            Request request,
            ICommandHandler<CancelBookingCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            if (!ObjectId.TryParse(request.CancelledBy, out ObjectId cancelledBy))
            {
                return Results.BadRequest("Invalid CancelledBy format");
            }

            CancelBookingCommand command = new(objectId, cancelledBy);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("CancelBooking")
        .WithSummary("Cancel a booking")
        .WithDescription("Cancels an existing booking reservation, changing status to cancelled and freeing the time slot")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsCancel);
    }
}