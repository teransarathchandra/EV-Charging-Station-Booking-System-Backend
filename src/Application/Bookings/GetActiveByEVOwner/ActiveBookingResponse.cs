/*
 * -----------------------------------------------------------
 * File:     ActiveBookingResponse.cs
 * Purpose:  Response DTO for active bookings with charging station details.
 * Author:   Teran Sarathchandra
 * Date:     18-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Domain.Bookings;

namespace Application.Bookings.GetActiveByEVOwner;

// Response DTO for active bookings including charging station information
public sealed record ActiveBookingResponse
{
    public string Id { get; init; } = string.Empty;
    public string? BookingNumber { get; init; }
    public string EVOwnerNIC { get; init; } = string.Empty;
    public string ChargingStationId { get; init; } = string.Empty;
    public string ChargingStationName { get; init; } = string.Empty;
    public string? StationCode { get; init; }
    public DateTime BookingDate { get; init; }
    public DateTime ReservationDateTime { get; init; }
    public DateTime? EndDateTime { get; init; }
    public int? PhysicalSlot { get; init; }
    public int? DurationMinutes { get; init; }
    public BookingStatus Status { get; init; }
    public string? QRCode { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime? UpdatedDate { get; init; }
}
