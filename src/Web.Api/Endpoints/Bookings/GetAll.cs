/*
 * -----------------------------------------------------------
 * File:     GetAll.cs
 * Purpose:  Handles HTTP requests for retrieving all bookings with pagination and filtering.
 * Author:   Teran Sarathchandra
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Bookings.GetAll;
using Domain.Bookings;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

// Maps the endpoint to retrieve all items or data.

internal sealed class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("bookings", async (
            IQueryHandler<GetAllBookingsQuery, PaginatedBookingResponse> handler,
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default) =>
        {
            // Parse status parameter manually with case-insensitive handling
            BookingStatus? bookingStatus = null;
            // Checks if 'status' is non-empty and attempts to parse it into 'bookingStatus' if valid
            if (!string.IsNullOrWhiteSpace(status) && !status.TryParseBookingStatus(out bookingStatus))
            {
                return Results.BadRequest($"Invalid status value '{status}'. Valid values are: {string.Join(", ", Enum.GetNames<BookingStatus>())}");
            }

            var query = new GetAllBookingsQuery(page, pageSize, search, bookingStatus, fromDate, toDate, sortBy, sortOrder);

            Result<PaginatedBookingResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .WithName("GetAllBookings")
        .WithSummary("Get all bookings with pagination, search, and filtering")
        .WithDescription("Returns a paginated list of bookings with support for search by EV Owner NIC, status filtering, date range filtering, and sorting")
        .Produces<PaginatedBookingResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .HasPermission(Permissions.BookingsRead);
    }
}
