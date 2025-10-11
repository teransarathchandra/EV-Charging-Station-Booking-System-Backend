/*
 * -----------------------------------------------------------
 * File:     Booking.cs
 * Purpose:  Domain entity representing charging station booking reservations.
 * Author:   Teran Sarathchandra
 * Date:     21-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Bookings;

public sealed class Booking : Entity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    [BsonElement("bookingNumber")]
    [StringLength(10)]
    public string? BookingNumber { get; set; }

    // Gets the effective booking number, ignoring the property if BookingNumber is null or empty

    [BsonIgnore]
    public string EffectiveBookingNumber 
    { 
        get 
        {
            if (string.IsNullOrEmpty(BookingNumber))
            {
                BookingNumber = GenerateBookingNumber();
            }
            return BookingNumber;
        }
    }

    [BsonElement("evOwnerNIC")]
    [Required]
    [StringLength(20)]
    public string EVOwnerNIC { get; set; } = string.Empty;

    [BsonElement("chargingStationId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId ChargingStationId { get; set; }

    [BsonElement("bookingDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime BookingDate { get; set; }

    [BsonElement("reservationDateTime")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [Required]
    public DateTime ReservationDateTime { get; set; }

    /// <summary>
    /// Physical charging slot number (1, 2, 3, 4, 5, etc.)
    /// Replaces the complex SlotId approach with simple slot numbering.
    /// </summary>
    [BsonElement("physicalSlot")]
    [Range(1, 50)]
    public int? PhysicalSlot { get; set; }

    /// <summary>
    /// Gets the effective physical slot number, defaulting to 1 if not set
    /// </summary>
    [BsonIgnore]
    public int EffectivePhysicalSlot => PhysicalSlot ?? 1;

    /// <summary>
    /// End time of the reservation. Calculated from ReservationDateTime + Duration.
    /// </summary>
    [BsonElement("endDateTime")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? EndDateTime { get; set; }

    /// <summary>
    /// Gets the effective end date time, calculated from ReservationDateTime + EffectiveDurationMinutes
    /// </summary>
    [BsonIgnore]
    public DateTime EffectiveEndDateTime => EndDateTime ?? ReservationDateTime.AddMinutes(EffectiveDurationMinutes);

    /// <summary>
    /// Duration of the booking in minutes (15, 30, 60, 120, etc.)
    /// </summary>
    [BsonElement("durationMinutes")]
    [Range(15, 480)] // 15 minutes to 8 hours max
    public int? DurationMinutes { get; set; }

    /// <summary>
    /// Gets the effective duration in minutes, defaulting to 60 minutes if not set
    /// </summary>
    [BsonIgnore]
    public int EffectiveDurationMinutes => DurationMinutes ?? 60;

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    [BsonElement("qrCode")]
    public string? QRCode { get; set; }

    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    [BsonElement("updatedDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? UpdatedDate { get; set; }

    [BsonElement("cancelledDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? CancelledDate { get; set; }

    [BsonElement("cancelledBy")]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId? CancelledBy { get; set; }

    [BsonElement("cancellationReason")]
    [StringLength(500)]
    public string? CancellationReason { get; set; }

    // Initializes a new instance of the Booking class.

    public Booking()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        BookingDate = DateTime.UtcNow;
    // Initializes a Booking with owner NIC, charging station ID, reservation date/time, slot, and duration
    }

    public Booking(string evOwnerNIC, ObjectId chargingStationId, DateTime reservationDateTime, int physicalSlot, int durationMinutes) : this()
    {
        EVOwnerNIC = evOwnerNIC;
        ChargingStationId = chargingStationId;
        ReservationDateTime = reservationDateTime;
        PhysicalSlot = physicalSlot;
        DurationMinutes = durationMinutes;
        EndDateTime = reservationDateTime.AddMinutes(durationMinutes);
    // Generates a unique booking number string.
    }

    private string GenerateBookingNumber()
    {
        DateTime timestamp = Id.CreationTime;
        long ticks = timestamp.Ticks;
        long remainder = ticks % 999999;
        long bookingNumber = remainder + 1;
        return $"B{bookingNumber:D6}";
    }

    /// <summary>
    /// Ensures EndDateTime is properly calculated based on ReservationDateTime and EffectiveDurationMinutes
    /// This method is useful for existing records that might not have EndDateTime properly set
    /// </summary>
    public void EnsureEndDateTimeCalculated()
    {
        if (ReservationDateTime != default && (!EndDateTime.HasValue || EndDateTime.Value < ReservationDateTime))
        {
            EndDateTime = ReservationDateTime.AddMinutes(EffectiveDurationMinutes);
        }
    }

    public bool IsReservationWithinAllowedTimeframe()
    {
        DateTime maxAllowedDate = BookingDate.AddDays(7);
        return ReservationDateTime <= maxAllowedDate && ReservationDateTime > BookingDate;
    // Checks if the object can be modified based on its current state
    }

    public bool CanBeModified()
    {
        DateTime minimumNoticeTime = DateTime.UtcNow.AddHours(12);
        return ReservationDateTime > minimumNoticeTime && 
               (Status == BookingStatus.Pending || Status == BookingStatus.Approved);
    // Approves an item or request identified by the provided QR code
    }

    public void Approve(string qrCode)
    {
        // Checks if the booking status is not pending before proceeding
        if (Status != BookingStatus.Pending)
        {
            throw new InvalidOperationException("Only pending bookings can be approved.");
        }

        Status = BookingStatus.Approved;
        QRCode = qrCode;
        UpdatedDate = DateTime.UtcNow;
    // Cancels an operation with optional user ID and reason.
    }

    public void Cancel(ObjectId? cancelledBy, string cancellationReason)
    {
        // Checks if the current object can be modified before proceeding
        if (!CanBeModified())
        {
            throw new InvalidOperationException("Booking cannot be cancelled within 12 hours of reservation time.");
        }

        Status = BookingStatus.Cancelled;
        CancelledDate = DateTime.UtcNow;
        CancelledBy = cancelledBy;
        CancellationReason = cancellationReason;
        UpdatedDate = DateTime.UtcNow;
    // Marks the current process or task as completed.
    }

    public void Complete()
    {
        // Checks if the booking status is not approved before proceeding
        if (Status != BookingStatus.Approved)
        {
            throw new InvalidOperationException("Only approved bookings can be completed.");
        }

        Status = BookingStatus.Completed;
        UpdatedDate = DateTime.UtcNow;
    // Updates the reservation time to the specified new date and time
    }

    public void UpdateReservationTime(DateTime newReservationDateTime)
    {
        // Checks if the current object can be modified before proceeding
        if (!CanBeModified())
        {
            throw new InvalidOperationException("Booking cannot be modified within 12 hours of reservation time.");
        }

        DateTime originalBookingDate = BookingDate;
        ReservationDateTime = newReservationDateTime;
        
        DateTime maxAllowedDate = originalBookingDate.AddDays(7);
        // Checks if the new reservation date is outside the allowed date range or before the original booking date
        if (newReservationDateTime > maxAllowedDate || newReservationDateTime <= originalBookingDate)
        {
            throw new ArgumentException("New reservation time must be within 7 days of original booking date.");
        }

        UpdatedDate = DateTime.UtcNow;
    }
}
