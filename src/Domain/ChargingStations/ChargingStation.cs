using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.ChargingStations;

/// <summary>
/// Represents a charging station where EV owners can book slots for charging
/// Includes location data, availability slots, and operational information
/// </summary>
public sealed class ChargingStation : Entity
{
    /// <summary>
    /// Unique identifier for the charging station document in MongoDB
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    /// <summary>
    /// Name/title of the charging station
    /// </summary>
    [BsonElement("name")]
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Geographic location of the charging station
    /// </summary>
    [BsonElement("location")]
    [Required]
    public Location Location { get; set; } = new();

    /// <summary>
    /// Physical address of the charging station
    /// </summary>
    [BsonElement("address")]
    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Type of charging station (AC or DC)
    /// </summary>
    [BsonElement("stationType")]
    [BsonRepresentation(BsonType.String)]
    public StationType StationType { get; set; }

    /// <summary>
    /// Total number of charging slots available at this station
    /// </summary>
    [BsonElement("totalSlots")]
    [Range(1, 50)]
    public int TotalSlots { get; set; }

    /// <summary>
    /// Number of currently available slots for booking
    /// </summary>
    [BsonElement("availableSlots")]
    [Range(0, 50)]
    public int AvailableSlots { get; set; }

    /// <summary>
    /// Indicates whether the charging station is active and operational
    /// </summary>
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date and time when the charging station was created
    /// </summary>
    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Reference to the User who created this charging station
    /// </summary>
    [BsonElement("createdBy")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId CreatedBy { get; set; }

    /// <summary>
    /// Array of time slots defining availability schedule
    /// </summary>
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

    /// <summary>
    /// Adds a new time slot to the charging station schedule
    /// </summary>
    /// <param name="timeSlot">The time slot to add</param>
    public void AddTimeSlot(TimeSlot timeSlot)
    {
        Schedule.Add(timeSlot);
    }

    /// <summary>
    /// Books a specific time slot for an EV owner
    /// </summary>
    /// <param name="slotId">ID of the slot to book</param>
    /// <param name="evOwnerId">ID of the EV owner making the booking</param>
    /// <returns>True if booking was successful, false otherwise</returns>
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

    /// <summary>
    /// Releases a booked time slot, making it available again
    /// </summary>
    /// <param name="slotId">ID of the slot to release</param>
    /// <returns>True if release was successful, false otherwise</returns>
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

    /// <summary>
    /// Checks if the station has any active bookings
    /// </summary>
    /// <returns>True if there are active bookings, false otherwise</returns>
    public bool HasActiveBookings()
    {
        return Schedule.Any(s => !s.IsAvailable && s.BookedBy.HasValue);
    }
}

/// <summary>
/// Represents the geographic location of a charging station
/// </summary>
public class Location
{
    /// <summary>
    /// Latitude coordinate
    /// </summary>
    [BsonElement("latitude")]
    [Range(-90, 90)]
    public double Latitude { get; set; }

    /// <summary>
    /// Longitude coordinate
    /// </summary>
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
