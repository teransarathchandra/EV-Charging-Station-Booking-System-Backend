using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.ChargingStations;

public sealed class ChargingStation : Entity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    [BsonElement("name")]
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [BsonElement("location")]
    [Required]
    public Location Location { get; set; } = new();

    [BsonElement("address")]
    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [BsonElement("stationType")]
    [BsonRepresentation(BsonType.String)]
    public StationType StationType { get; set; }

    [BsonElement("totalSlots")]
    [Range(1, 50)]
    public int TotalSlots { get; set; }

    [BsonElement("availableSlots")]
    [Range(0, 50)]
    public int AvailableSlots { get; set; }

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    [BsonElement("createdBy")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId CreatedBy { get; set; }

    [BsonElement("schedule")]
    public List<TimeSlot> Schedule { get; set; }

    public ChargingStation()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        Schedule = new List<TimeSlot>();
    }

    public ChargingStation(string name, Location location, string address, StationType stationType, 
                          int totalSlots, ObjectId createdBy) : this()
    {
        Name = name;
        Location = location;
        Address = address;
        StationType = stationType;
        TotalSlots = totalSlots;
        AvailableSlots = totalSlots;
        CreatedBy = createdBy;
    }

    public void AddTimeSlot(TimeSlot timeSlot)
    {
        Schedule.Add(timeSlot);
    }

    public bool BookTimeSlot(string slotId, ObjectId evOwnerId)
    {
        TimeSlot? slot = Schedule.FirstOrDefault(s => s.SlotId == slotId && s.IsAvailable);
        if (slot == null) 
        {
            return false;
        }

        slot.IsAvailable = false;
        slot.BookedBy = evOwnerId;
        AvailableSlots = Math.Max(0, AvailableSlots - 1);
        return true;
    }

    public bool ReleaseTimeSlot(string slotId)
    {
        TimeSlot? slot = Schedule.FirstOrDefault(s => s.SlotId == slotId && !s.IsAvailable);
        if (slot == null) 
        {
            return false;
        }

        slot.IsAvailable = true;
        slot.BookedBy = null;
        AvailableSlots = Math.Min(TotalSlots, AvailableSlots + 1);
        return true;
    }

    public bool HasActiveBookings()
    {
        return Schedule.Any(s => !s.IsAvailable && s.BookedBy.HasValue);
    }
}

public class Location
{
    [BsonElement("latitude")]
    [Range(-90, 90)]
    public double Latitude { get; set; }

    [BsonElement("longitude")]
    [Range(-180, 180)]
    public double Longitude { get; set; }

    public Location() { }

    public Location(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
}
