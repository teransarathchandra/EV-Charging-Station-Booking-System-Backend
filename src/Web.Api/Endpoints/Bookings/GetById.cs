/*
 * -----------------------------------------------------------
 * File:     GetById.cs
 * Purpose:  Handles HTTP requests for retrieving a booking by ID.
 * Author:   Teran Sarathchandra
 * Date:     24-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Bookings.GetAll;
using Application.Bookings.GetById;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

// Defines an endpoint for retrieving an entity by its ID within the application.

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Handles HTTP GET request to retrieve a booking by ID, parsing the ID and invoking the query handler
        app.MapGet("bookings/{id}", async (
            string id,
            IQueryHandler<GetBookingByIdQuery, BookingResponse> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            GetBookingByIdQuery query = new(objectId);

            Result<BookingResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("GetBookingById")
        .WithSummary("Get booking by ID")
        .WithDescription("Retrieves a specific booking reservation by its unique identifier")
        .Produces<BookingResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsRead);
    }
}
