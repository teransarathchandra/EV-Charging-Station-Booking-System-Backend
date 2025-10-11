/*
 * -----------------------------------------------------------
 * File:     GetByEVOwner.cs
 * Purpose:  Handles HTTP requests for retrieving bookings by EV owner.
 * Author:   Teran Sarathchandra
 * Date:     26-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Bookings.GetByEVOwner;
using Domain.Bookings;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

// Maps the endpoint for retrieving entities by EVOwner to the route builder

internal sealed class GetByEVOwner : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("bookings/evowner/{evOwnerNIC}", async (
            string evOwnerNIC,
            IQueryHandler<GetBookingsByEVOwnerQuery, IReadOnlyList<Booking>> handler,
            CancellationToken cancellationToken) =>
        {
            GetBookingsByEVOwnerQuery query = new(evOwnerNIC);

            Result<IReadOnlyList<Booking>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("GetBookingsByEVOwner")
        .WithSummary("Get bookings by EV owner")
        .WithDescription("Retrieves all booking reservations for a specific EV owner by their NIC")
        .Produces<IReadOnlyList<Booking>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsRead);
    }
}
