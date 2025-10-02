using Application.Abstractions.Messaging;
using Application.Bookings.GetById;
using Domain.Bookings;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("bookings/{id}", async (
            string id,
            IQueryHandler<GetBookingByIdQuery, Booking> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            GetBookingByIdQuery query = new(objectId);

            Result<Booking> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("GetBookingById")
        .WithSummary("Get booking by ID")
        .WithDescription("Retrieves a specific booking reservation by its unique identifier")
        .Produces<Booking>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsRead);
    }
}