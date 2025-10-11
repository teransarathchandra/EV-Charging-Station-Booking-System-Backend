/*
 * -----------------------------------------------------------
 * File:     GetBookingByIdQueryHandler.cs
 * Purpose:  Handles queries for retrieving a booking by ID.
 * Author:   Teran Sarathchandra
 * Date:     24-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Bookings.GetAll;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.GetById;

// Handles queries to retrieve a booking by its ID from the database.

internal sealed class GetBookingByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetBookingByIdQuery, BookingResponse>
{
    // Handles the GetBookingByIdQuery asynchronously to retrieve a booking by its ID and returns the result.
    public async Task<Result<BookingResponse>> Handle(GetBookingByIdQuery query, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == query.Id, cancellationToken);

        // Checks if the booking object is null before proceeding

        if (booking is null)
        {
            return Result.Failure<BookingResponse>(
                Error.NotFound("Booking.NotFound", "Booking not found"));
        }

        // Fetch related EV Owner details
        EVOwner? evOwner = await context.EVOwners
            .FirstOrDefaultAsync(ev => ev.NIC == booking.EVOwnerNIC, cancellationToken);

        // Fetch related Charging Station details
        ChargingStation? chargingStation = await context.ChargingStations
            .FirstOrDefaultAsync(cs => cs.Id == booking.ChargingStationId, cancellationToken);

        string firstName = evOwner?.FirstName ?? "Unknown";
        string lastName = evOwner?.LastName ?? "User";
        string fullName = $"{firstName} {lastName}".Trim();
        string stationName = chargingStation?.Name ?? "Unknown Station";
        string stationCode = chargingStation?.StationCode ?? "UNKNOWN";

        // Get cancellation user information if booking was cancelled
        string? cancelledByName = null;
        string? cancelledByRole = null;
        // Checks if the booking has been canceled by a user or system.
        if (booking.CancelledBy.HasValue)
        {
            // Check if cancelled by admin user first
            Domain.Users.User? cancelUser = await context.Users
                .FirstOrDefaultAsync(u => u.Id == booking.CancelledBy.Value, cancellationToken);
            
            // Checks if the cancelUser object is not null before proceeding
            
            if (cancelUser is not null)
            {
                Domain.UserRoles.UserRole? userRole = await context.UserRoles
                    .FirstOrDefaultAsync(ur => ur.Id == cancelUser.UserRoleId, cancellationToken);
                
                cancelledByName = $"{cancelUser.FirstName} {cancelUser.LastName}".Trim();
                cancelledByRole = userRole?.Name ?? "Admin";
            }
            else
            {
                cancelledByName = "Unknown User";
                cancelledByRole = "Unknown";
            // Handles the case when the booking status is Cancelled
            }
        }
        else if (booking.Status == BookingStatus.Cancelled)
        {
            // Checks if evOwner is not null before proceeding
            if (evOwner is not null)
            {
                cancelledByName = $"{evOwner.FirstName} {evOwner.LastName}".Trim();
                cancelledByRole = "EV Owner";
            }
            else
            {
                cancelledByName = "Self-Cancelled";
                cancelledByRole = "EV Owner";
            }
        }

        var response = new BookingResponse
        {
            Id = booking.Id.ToString(),
            BookingNumber = booking.EffectiveBookingNumber,
            EVOwnerNIC = booking.EVOwnerNIC,
            EVOwnerFirstName = firstName,
            EVOwnerLastName = lastName,
            EVOwnerFullName = fullName,
            ChargingStationId = booking.ChargingStationId.ToString(),
            StationCode = stationCode,
            ChargingStationName = stationName,
            BookingDate = booking.BookingDate,
            ReservationDateTime = booking.ReservationDateTime,
            Status = booking.Status,
            QRCode = booking.QRCode,
            CreatedDate = booking.CreatedDate,
            UpdatedDate = booking.UpdatedDate,
            CancelledDate = booking.CancelledDate,
            CancelledBy = booking.CancelledBy?.ToString(),
            CancelledByName = cancelledByName,
            CancelledByRole = cancelledByRole,
            CancellationReason = booking.CancellationReason,
            CanBeModified = booking.CanBeModified()
        };

        return response;
    }
}
