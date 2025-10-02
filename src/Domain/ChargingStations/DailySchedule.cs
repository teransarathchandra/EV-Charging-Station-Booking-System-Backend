using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Domain.ChargingStations;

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