using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.EVOwners.GetMyBookings;

internal sealed class GetMyBookingsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetMyBookingsQuery, IReadOnlyList<MyBookingResponse>>
{
    public async Task<Result<IReadOnlyList<MyBookingResponse>>> Handle(GetMyBookingsQuery query, CancellationToken cancellationToken)
    {
        List<Booking> bookings = await context.Bookings
            .Where(b => b.EVOwnerNIC == query.NIC)
            .OrderByDescending(b => b.CreatedDate)
            .ToListAsync(cancellationToken);

        Dictionary<ObjectId, ChargingStation> stationsById = await GetChargingStationsAsync(bookings, cancellationToken);

        var results = bookings
            .Select(booking =>
            {
                ChargingStation? station = stationsById.GetValueOrDefault(booking.ChargingStationId);

                ChargingStationLocationResponse? locationResponse = null;
                ChargingStationSummaryResponse? stationResponse = null;

                if (station is not null)
                {
                    if (station.Location is not null)
                    {
                        locationResponse = new ChargingStationLocationResponse
                        {
                            City = station.Location.City,
                            Latitude = station.Location.Latitude,
                            Longitude = station.Location.Longitude
                        };
                    }

                    stationResponse = new ChargingStationSummaryResponse
                    {
                        Name = station.Name,
                        PricePerHour = station.PricePerHour,
                        StationCode = station.StationCode,
                        StationType = station.StationType.ToString(),
                        Location = locationResponse
                    };
                }

                return new MyBookingResponse
                {
                    Id = booking.Id.ToString(),
                    BookingNumber = booking.EffectiveBookingNumber,
                    EVOwnerNIC = booking.EVOwnerNIC,
                    ChargingStationId = booking.ChargingStationId.ToString(),
                    ChargingStation = stationResponse,
                    BookingDate = booking.BookingDate,
                    ReservationDateTime = booking.ReservationDateTime,
                    PhysicalSlot = booking.EffectivePhysicalSlot,
                    EndDateTime = booking.EffectiveEndDateTime,
                    DurationMinutes = booking.EffectiveDurationMinutes,
                    Status = booking.Status,
                    QRCode = booking.QRCode,
                    CreatedDate = booking.CreatedDate,
                    UpdatedDate = booking.UpdatedDate,
                    CancelledDate = booking.CancelledDate,
                    CancelledBy = booking.CancelledBy?.ToString(),
                    CancellationReason = booking.CancellationReason
                };
            })
            .ToList();

        return results.AsReadOnly();
    }

    private async Task<Dictionary<ObjectId, ChargingStation>> GetChargingStationsAsync(
        IEnumerable<Booking> bookings,
        CancellationToken cancellationToken)
    {
        var stationIds = bookings
            .Select(b => b.ChargingStationId)
            .Distinct()
            .ToList();

        if (stationIds.Count == 0)
        {
            return new Dictionary<ObjectId, ChargingStation>();
        }

        List<ChargingStation> stations = await context.ChargingStations
            .Where(cs => stationIds.Contains(cs.Id))
            .ToListAsync(cancellationToken);

        return stations.ToDictionary(cs => cs.Id);
    }
}
