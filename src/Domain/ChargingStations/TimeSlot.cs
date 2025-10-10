/*
 * -----------------------------------------------------------
 * File:     TimeSlot.cs
 * Purpose:  Value object representing time slots for charging station availability.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Domain.ChargingStations;

public class TimeSlot
{
    [BsonElement("slotId")]
    [Required]
    public string SlotId { get; set; }

    [BsonElement("startTime")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [Required]
    public DateTime StartTime { get; set; }

    [BsonElement("endTime")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [Required]
    public DateTime EndTime { get; set; }

    [BsonElement("isAvailable")]
    public bool IsAvailable { get; set; } = true;

    [BsonElement("bookedBy")]
    public string? BookedBy { get; set; }

    // Initializes a new instance of the TimeSlot class.

    public TimeSlot()
    {
        SlotId = Guid.NewGuid().ToString();
    // Initializes a TimeSlot instance with specified start and end times.
    }

    public TimeSlot(DateTime startTime, DateTime endTime) : this()
    {
        StartTime = startTime;
        EndTime = endTime;
    }
}
