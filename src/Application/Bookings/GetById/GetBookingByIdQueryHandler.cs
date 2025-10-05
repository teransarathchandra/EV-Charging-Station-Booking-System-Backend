using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Bookings.GetAll;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.GetById;

internal sealed class GetBookingByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetBookingByIdQuery, BookingResponse>
{
    public async Task<Result<BookingResponse>> Handle(GetBookingByIdQuery query, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == query.Id, cancellationToken);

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

        var response = new BookingResponse
        {
            Id = booking.Id.ToString(),
            BookingNumber = booking.BookingNumber,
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
            CanBeModified = booking.CanBeModified()
        };

        return response;
    }
}