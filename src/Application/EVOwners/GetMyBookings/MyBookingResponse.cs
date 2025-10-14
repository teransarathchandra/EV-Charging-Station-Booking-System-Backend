using Domain.Bookings;

namespace Application.EVOwners.GetMyBookings;

public sealed record MyBookingResponse
{
    public string Id { get; init; } = string.Empty;
    public string BookingNumber { get; init; } = string.Empty;
    public string EVOwnerNIC { get; init; } = string.Empty;
    public string ChargingStationId { get; init; } = string.Empty;
    public ChargingStationSummaryResponse? ChargingStation { get; init; }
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

public sealed record ChargingStationSummaryResponse
{
    public string Name { get; init; } = string.Empty;
    public int PricePerHour { get; init; }
    public string StationCode { get; init; } = string.Empty;
    public string StationType { get; init; } = string.Empty;
    public ChargingStationLocationResponse? Location { get; init; }
}

public sealed record ChargingStationLocationResponse
{
    public string City { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
