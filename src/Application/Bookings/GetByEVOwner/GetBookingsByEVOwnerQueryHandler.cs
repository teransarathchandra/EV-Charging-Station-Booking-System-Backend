/*
 * -----------------------------------------------------------
 * File:     GetBookingsByEVOwnerQueryHandler.cs
 * Purpose:  Handles queries for retrieving bookings by EV owner.
 * Author:   Teran Sarathchandra
 * Date:     26-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.GetByEVOwner;

internal sealed class GetBookingsByEVOwnerQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetBookingsByEVOwnerQuery, IReadOnlyList<Booking>>
{
    public async Task<Result<IReadOnlyList<Booking>>> Handle(GetBookingsByEVOwnerQuery query, CancellationToken cancellationToken)
    {
        List<Booking> bookings = await context.Bookings
            .Where(b => b.EVOwnerNIC == query.EVOwnerNIC)
            .OrderByDescending(b => b.CreatedDate)
            .ToListAsync(cancellationToken);

        return bookings.AsReadOnly();
    }
}
