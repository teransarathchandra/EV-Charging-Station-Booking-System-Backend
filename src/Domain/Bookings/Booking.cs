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

    public Booking()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        BookingDate = DateTime.UtcNow;
    }

    public Booking(string evOwnerNIC, ObjectId chargingStationId, DateTime reservationDateTime) : this()
    {
        EVOwnerNIC = evOwnerNIC;
        ChargingStationId = chargingStationId;
        ReservationDateTime = reservationDateTime;
    }

    private string GenerateBookingNumber()
    {
        DateTime timestamp = Id.CreationTime;
        long ticks = timestamp.Ticks;
        long remainder = ticks % 999999;
        long bookingNumber = remainder + 1;
        return $"B{bookingNumber:D6}";
    }

    public bool IsReservationWithinAllowedTimeframe()
    {
        DateTime maxAllowedDate = BookingDate.AddDays(7);
        return ReservationDateTime <= maxAllowedDate && ReservationDateTime > BookingDate;
    }

    public bool CanBeModified()
    {
        DateTime minimumNoticeTime = DateTime.UtcNow.AddHours(12);
        return ReservationDateTime > minimumNoticeTime && 
               (Status == BookingStatus.Pending || Status == BookingStatus.Approved);
    }

    public void Approve(string qrCode)
    {
        if (Status != BookingStatus.Pending)
        {
            throw new InvalidOperationException("Only pending bookings can be approved.");
        }

        Status = BookingStatus.Approved;
        QRCode = qrCode;
        UpdatedDate = DateTime.UtcNow;
    }

    public void Cancel(ObjectId? cancelledBy, string cancellationReason)
    {
        if (!CanBeModified())
        {
            throw new InvalidOperationException("Booking cannot be cancelled within 12 hours of reservation time.");
        }

        Status = BookingStatus.Cancelled;
        CancelledDate = DateTime.UtcNow;
        CancelledBy = cancelledBy;
        CancellationReason = cancellationReason;
        UpdatedDate = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status != BookingStatus.Approved)
        {
            throw new InvalidOperationException("Only approved bookings can be completed.");
        }

        Status = BookingStatus.Completed;
        UpdatedDate = DateTime.UtcNow;
    }

    public void UpdateReservationTime(DateTime newReservationDateTime)
    {
        if (!CanBeModified())
        {
            throw new InvalidOperationException("Booking cannot be modified within 12 hours of reservation time.");
        }

        DateTime originalBookingDate = BookingDate;
        ReservationDateTime = newReservationDateTime;
        
        DateTime maxAllowedDate = originalBookingDate.AddDays(7);
        if (newReservationDateTime > maxAllowedDate || newReservationDateTime <= originalBookingDate)
        {
            throw new ArgumentException("New reservation time must be within 7 days of original booking date.");
        }

        UpdatedDate = DateTime.UtcNow;
    }
}
