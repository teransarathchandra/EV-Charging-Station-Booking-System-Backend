using Domain.Bookings;

namespace Application.EVOwners.GetMyBookings;

public sealed record MyBookingResponse
{
    public string Id { get; init; } = string.Empty;
    public string BookingNumber { get; init; } = string.Empty;
    public string EVOwnerNIC { get; init; } = string.Empty;
    public string ChargingStationId { get; init; } = string.Empty;
    public DateTime BookingDate { get; init; }
    public DateTime ReservationDateTime { get; init; }
    public int PhysicalSlot { get; init; }
    public DateTime EndDateTime { get; init; }
    public int DurationMinutes { get; init; }
    public BookingStatus Status { get; init; }
    public string? QRCode { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime? UpdatedDate { get; init; }
    public DateTime? CancelledDate { get; init; }
    public string? CancelledBy { get; init; }
    public string? CancellationReason { get; init; }
}

