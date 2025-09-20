using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Domain.ChargingStations;

/// <summary>
/// Represents a time slot for charging station availability
/// This class is used as a nested document within ChargingStation
/// </summary>
public class TimeSlot
{
    /// <summary>
    /// Unique identifier for the time slot
    /// </summary>
    [BsonElement("slotId")]
    [Required]
    public string SlotId { get; set; }

    /// <summary>
    /// Start time of the availability slot
    /// </summary>
    [BsonElement("startTime")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [Required]
    public DateTime StartTime { get; set; }

    /// <summary>
    /// End time of the availability slot
    /// </summary>
    [BsonElement("endTime")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [Required]
    public DateTime EndTime { get; set; }

    /// <summary>
    /// Indicates whether this time slot is available for booking
    /// </summary>
    [BsonElement("isAvailable")]
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Reference to the EV Owner who has booked this slot (if booked)
    /// </summary>
    [BsonElement("bookedBy")]
    [BsonIgnoreIfNull]
    public ObjectId? BookedBy { get; set; }

    public TimeSlot()
    {
        SlotId = Guid.NewGuid().ToString();
    }

    public TimeSlot(DateTime startTime, DateTime endTime) : this()
    {
        StartTime = startTime;
        EndTime = endTime;
    }
}
