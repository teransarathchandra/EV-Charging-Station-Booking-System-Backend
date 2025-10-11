/*
 * -----------------------------------------------------------
 * File:     DailySchedule.cs
 * Purpose:  Value object representing daily schedule for charging stations.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Domain.ChargingStations;

public enum DayOfWeek
{
    MONDAY = 0,
    TUESDAY = 1,
    WEDNESDAY = 2,
    THURSDAY = 3,
    FRIDAY = 4,
    SATURDAY = 5,
    SUNDAY = 6
}

public class DailySchedule
{
    [BsonElement("dayOfWeek")]
    [BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public DayOfWeek DayOfWeek { get; set; }

    [BsonElement("isOpen")]
    public bool IsOpen { get; set; }

    [BsonElement("timeSlots")]
    public List<TimeSlotInfo> TimeSlots { get; set; } = new();
}

public class TimeSlotInfo
{
    [BsonElement("startTime")]
    [Required]
    public string StartTime { get; set; } = string.Empty; // Format: "HH:mm"

    [BsonElement("endTime")]
    [Required]
    public string EndTime { get; set; } = string.Empty; // Format: "HH:mm"
}
