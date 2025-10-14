using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;
using Domain.Bookings;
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

        var results = bookings
            .Select(b => new MyBookingResponse
            {
                Id = b.Id.ToString(),
                BookingNumber = b.EffectiveBookingNumber,
                EVOwnerNIC = b.EVOwnerNIC,
                ChargingStationId = b.ChargingStationId.ToString(),
                BookingDate = b.BookingDate,
                ReservationDateTime = b.ReservationDateTime,
                PhysicalSlot = b.EffectivePhysicalSlot,
                EndDateTime = b.EffectiveEndDateTime,
                DurationMinutes = b.EffectiveDurationMinutes,
                Status = b.Status,
                QRCode = b.QRCode,
                CreatedDate = b.CreatedDate,
                UpdatedDate = b.UpdatedDate,
                CancelledDate = b.CancelledDate,
                CancelledBy = b.CancelledBy?.ToString(),
                CancellationReason = b.CancellationReason
            })
            .ToList();

        return results.AsReadOnly();
    }
}
