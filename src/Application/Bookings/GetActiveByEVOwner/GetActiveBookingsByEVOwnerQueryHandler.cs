/*
 * -----------------------------------------------------------
 * File:     GetActiveBookingsByEVOwnerQueryHandler.cs
 * Purpose:  Handles queries for retrieving active bookings by EV owner.
 * Author:   Teran Sarathchandra
 * Date:     18-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.GetActiveByEVOwner;

// Handles queries to retrieve active bookings (Pending, Approved) for a specific EV owner

internal sealed class GetActiveBookingsByEVOwnerQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetActiveBookingsByEVOwnerQuery, IReadOnlyList<Booking>>
{
    // Handles the query to retrieve active bookings for a specific EV owner by NIC
    public async Task<Result<IReadOnlyList<Booking>>> Handle(GetActiveBookingsByEVOwnerQuery query, CancellationToken cancellationToken)
    {
        // Retrieve only active bookings (Pending or Approved status)
        List<Booking> activeBookings = await context.Bookings
            .Where(b => b.EVOwnerNIC == query.EVOwnerNIC &&
                       (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Approved))
            .OrderByDescending(b => b.ReservationDateTime)
            .ToListAsync(cancellationToken);

        return activeBookings.AsReadOnly();
    }
}
