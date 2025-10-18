/*
 * -----------------------------------------------------------
 * File:     GetActiveByEVOwner.cs
 * Purpose:  Handles HTTP requests for retrieving active bookings by EV owner.
 * Author:   Teran Sarathchandra
 * Date:     18-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Bookings.GetActiveByEVOwner;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

// Maps the endpoint for retrieving active bookings by EV owner to the route builder

internal sealed class GetActiveByEVOwner : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("bookings/evowner/{evOwnerNIC}/active", async (
            string evOwnerNIC,
            IQueryHandler<GetActiveBookingsByEVOwnerQuery, IReadOnlyList<ActiveBookingResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            GetActiveBookingsByEVOwnerQuery query = new(evOwnerNIC);

            Result<IReadOnlyList<ActiveBookingResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("GetActiveBookingsByEVOwner")
        .WithSummary("Get active bookings by EV owner")
        .WithDescription("Retrieves active booking reservations (Pending and Approved) for a specific EV owner by their NIC with charging station details")
        .Produces<IReadOnlyList<ActiveBookingResponse>>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.BookingsRead);
    }
}
