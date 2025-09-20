using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Bookings;

/// <summary>
/// Represents a booking made by an EV owner for a charging station slot
/// Includes business rules for reservation timing and cancellation policies
/// </summary>
public sealed class Booking : Entity
{
    /// <summary>
    /// Unique identifier for the booking document in MongoDB
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    /// <summary>
    /// Reference to the EV Owner who made this booking
    /// </summary>
    [BsonElement("evOwnerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId EVOwnerId { get; set; }

    /// <summary>
    /// Reference to the Charging Station for this booking
    /// </summary>
    [BsonElement("chargingStationId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId ChargingStationId { get; set; }

    /// <summary>
    /// Date when the booking was made (for 7-day rule validation)
    /// </summary>
    [BsonElement("bookingDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime BookingDate { get; set; }

    /// <summary>
    /// Scheduled date and time for the charging reservation
    /// </summary>
    [BsonElement("reservationDateTime")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [Required]
    public DateTime ReservationDateTime { get; set; }

    /// <summary>
    /// Current status of the booking
    /// </summary>
    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    /// <summary>
    /// QR code generated after booking approval for station access
    /// </summary>
    [BsonElement("qrCode")]
    [BsonIgnoreIfNull]
    public string? QRCode { get; set; }

    /// <summary>
    /// Date and time when the booking was created
    /// </summary>
    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Date and time when the booking was last updated
    /// </summary>
    [BsonElement("updatedDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonIgnoreIfNull]
    public DateTime? UpdatedDate { get; set; }

    /// <summary>
    /// Date and time when the booking was cancelled (if applicable)
    /// </summary>
    [BsonElement("cancelledDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonIgnoreIfNull]
    public DateTime? CancelledDate { get; set; }

    /// <summary>
    /// Reference to the User or EVOwner who cancelled the booking
    /// </summary>
    [BsonElement("cancelledBy")]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonIgnoreIfNull]
    public ObjectId? CancelledBy { get; set; }

    public Booking()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        BookingDate = DateTime.UtcNow;
    }

    public Booking(ObjectId evOwnerId, ObjectId chargingStationId, DateTime reservationDateTime) : this()
    {
        EVOwnerId = evOwnerId;
        ChargingStationId = chargingStationId;
        ReservationDateTime = reservationDateTime;
    }

    /// <summary>
    /// Validates if the reservation date is within the 7-day booking window
    /// </summary>
    /// <returns>True if reservation is within allowed timeframe</returns>
    public bool IsReservationWithinAllowedTimeframe()
    {
        DateTime maxAllowedDate = BookingDate.AddDays(7);
        return ReservationDateTime <= maxAllowedDate && ReservationDateTime > BookingDate;
    }

    /// <summary>
    /// Validates if the booking can be updated/cancelled (12+ hours before reservation)
    /// </summary>
    /// <returns>True if booking can be modified</returns>
    public bool CanBeModified()
    {
        DateTime minimumNoticeTime = DateTime.UtcNow.AddHours(12);
        return ReservationDateTime > minimumNoticeTime && 
               (Status == BookingStatus.Pending || Status == BookingStatus.Approved);
    }

    /// <summary>
    /// Approves the booking and generates a QR code
    /// </summary>
    /// <param name="qrCode">Generated QR code for station access</param>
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

    /// <summary>
    /// Cancels the booking
    /// </summary>
    /// <param name="cancelledBy">ID of the user/owner cancelling the booking</param>
    public void Cancel(ObjectId cancelledBy)
    {
        if (!CanBeModified())
        {
            throw new InvalidOperationException("Booking cannot be cancelled within 12 hours of reservation time.");
        }

        Status = BookingStatus.Cancelled;
        CancelledDate = DateTime.UtcNow;
        CancelledBy = cancelledBy;
        UpdatedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the booking as in progress (charging session started)
    /// </summary>
    public void StartCharging()
    {
        if (Status != BookingStatus.Approved)
        {
            throw new InvalidOperationException("Only approved bookings can be started.");
        }

        Status = BookingStatus.InProgress;
        UpdatedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Completes the booking (charging session finished)
    /// </summary>
    public void Complete()
    {
        if (Status != BookingStatus.InProgress)
        {
            throw new InvalidOperationException("Only in-progress bookings can be completed.");
        }

        Status = BookingStatus.Completed;
        UpdatedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the reservation time (if allowed)
    /// </summary>
    /// <param name="newReservationDateTime">New reservation date and time</param>
    public void UpdateReservationTime(DateTime newReservationDateTime)
    {
        if (!CanBeModified())
        {
            throw new InvalidOperationException("Booking cannot be modified within 12 hours of reservation time.");
        }

        DateTime originalBookingDate = BookingDate;
        ReservationDateTime = newReservationDateTime;
        
        // Validate the new reservation time is within 7 days of original booking
        DateTime maxAllowedDate = originalBookingDate.AddDays(7);
        if (newReservationDateTime > maxAllowedDate || newReservationDateTime <= originalBookingDate)
        {
            throw new ArgumentException("New reservation time must be within 7 days of original booking date.");
        }

        UpdatedDate = DateTime.UtcNow;
    }
}
