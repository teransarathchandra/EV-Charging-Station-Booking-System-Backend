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

// Handles queries to retrieve active bookings (Pending, Approved) for a specific EV owner with station details

internal sealed class GetActiveBookingsByEVOwnerQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetActiveBookingsByEVOwnerQuery, IReadOnlyList<ActiveBookingResponse>>
{
    // Handles the query to retrieve active bookings for a specific EV owner by NIC with charging station information
    public async Task<Result<IReadOnlyList<ActiveBookingResponse>>> Handle(GetActiveBookingsByEVOwnerQuery query, CancellationToken cancellationToken)
    {
        // Retrieve active bookings first
        List<Booking> bookings = await context.Bookings
            .Where(b => b.EVOwnerNIC == query.EVOwnerNIC &&
                       (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Approved))
            .OrderByDescending(b => b.ReservationDateTime)
            .ToListAsync(cancellationToken);

        // If no bookings found, return empty list
        if (bookings.Count == 0)
        {
            return Array.Empty<ActiveBookingResponse>().ToList().AsReadOnly();
        }

        // Get all unique charging station IDs from bookings
        var stationIds = bookings.Select(b => b.ChargingStationId).Distinct().ToList();

        // Fetch all charging stations in one query
        List<Domain.ChargingStations.ChargingStation> stations = await context.ChargingStations
            .Where(s => stationIds.Contains(s.Id))
            .ToListAsync(cancellationToken);

        // Create a dictionary for fast lookup
        var stationLookup = stations.ToDictionary(s => s.Id);

        // Map bookings to response DTOs with station information
        var activeBookings = bookings.Select(booking =>
        {
            Domain.ChargingStations.ChargingStation? station = stationLookup.GetValueOrDefault(booking.ChargingStationId);
            
            return new ActiveBookingResponse
            {
                Id = booking.Id.ToString(),
                BookingNumber = booking.BookingNumber,
                EVOwnerNIC = booking.EVOwnerNIC,
                ChargingStationId = booking.ChargingStationId.ToString(),
                ChargingStationName = station?.Name ?? "Unknown Station",
                StationCode = station?.StationCode,
                BookingDate = booking.BookingDate,
                ReservationDateTime = booking.ReservationDateTime,
                EndDateTime = booking.EndDateTime,
                PhysicalSlot = booking.PhysicalSlot,
                DurationMinutes = booking.DurationMinutes,
                Status = booking.Status,
                QRCode = booking.QRCode,
                CreatedDate = booking.CreatedDate,
                UpdatedDate = booking.UpdatedDate
            };
        }).ToList();

        return activeBookings.AsReadOnly();
    }
}
