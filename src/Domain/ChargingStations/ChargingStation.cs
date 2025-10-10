/*
 * -----------------------------------------------------------
 * File:     ChargingStation.cs
 * Purpose:  Domain entity representing charging stations for electric vehicles.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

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

    [BsonElement("stationCode")]
    [Required]
    [StringLength(10)]
    public string StationCode { get; set; }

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

    [BsonElement("pricePerHour")]
    [Range(0, 10000)]
    public int PricePerHour { get; set; } = 150;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    [BsonElement("createdBy")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId CreatedBy { get; set; }

    /// <summary>
    /// Operating hours for each day of the week (maximum 7 records).
    /// Replaces the massive Schedule/TimeSlot collection approach.
    /// </summary>
    [BsonElement("operatingHours")]
    private List<OperatingHours>? _operatingHours;
    
    public List<OperatingHours> OperatingHours 
    { 
        get 
        {
            // Ensure the collection is never null - important for MongoDB EF Core
            if (_operatingHours is null)
            {
                _operatingHours = new List<OperatingHours>();
                InitializeDefaultOperatingHours();
            }
            return _operatingHours;
        }
        set => _operatingHours = value;
    }

    public ChargingStation()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        _operatingHours = new List<OperatingHours>();
        StationCode = string.Empty;
        InitializeDefaultOperatingHours();
    }

    public ChargingStation(string name, Location location, string address, StationType stationType, 
                          int totalSlots, int pricePerHour, ObjectId createdBy) : this()
    {
        Name = name;
        Location = location;
        Address = address;
        StationType = stationType;
        TotalSlots = totalSlots;
        AvailableSlots = totalSlots;
        PricePerHour = pricePerHour;
        CreatedBy = createdBy;
        StationCode = GenerateStationCode();
    }

    public ChargingStation(string name, Location location, StationType stationType, 
                          int totalSlots, int pricePerHour, ObjectId createdBy) : this()
    {
        Name = name;
        Location = location;
        Address = string.Empty;
        StationType = stationType;
        TotalSlots = totalSlots;
        AvailableSlots = totalSlots;
        PricePerHour = pricePerHour;
        CreatedBy = createdBy;
        StationCode = GenerateStationCode();
    }

    /// <summary>
    /// Creates operating hours for this charging station.
    /// </summary>
    public void SetOperatingHours(List<OperatingHours> operatingHours)
    {
        if (operatingHours == null || !operatingHours.Any())
        {
            throw new ArgumentException("Operating hours cannot be null or empty");
        }

        OperatingHours = operatingHours;
    }

    /// <summary>
    /// Checks if the station is open at a specific date and time.
    /// </summary>
    public bool IsOpenAt(DateTime dateTime)
    {
        if (!IsActive) 
        {
            return false;
        }

        System.DayOfWeek dayOfWeek = dateTime.DayOfWeek;
        var timeOnly = TimeOnly.FromDateTime(dateTime);

        OperatingHours operatingHour = OperatingHours.FirstOrDefault(oh => oh.DayOfWeek == dayOfWeek);
        return operatingHour?.IsTimeWithinOperatingHours(timeOnly) ?? false;
    }

    /// <summary>
    /// Checks if a time range is within operating hours for the given date.
    /// </summary>
    public bool IsTimeRangeWithinOperatingHours(DateTime startTime, DateTime endTime)
    {
        if (!IsActive) 
        {
            return false;
        }

        // Check if both times are within the same day and operating hours
        if (startTime.Date != endTime.Date)
        {
            // Handle overnight bookings if needed in the future
            return false;
        }

        System.DayOfWeek dayOfWeek = startTime.DayOfWeek;
        var startTimeOnly = TimeOnly.FromDateTime(startTime);
        var endTimeOnly = TimeOnly.FromDateTime(endTime);

        OperatingHours operatingHour = OperatingHours.FirstOrDefault(oh => oh.DayOfWeek == dayOfWeek);
        return operatingHour?.IsTimeRangeWithinOperatingHours(startTimeOnly, endTimeOnly) ?? false;
    }

    public void Activate() => IsActive = true;
    
    public void Deactivate() => IsActive = false;

    /// <summary>
    /// Initializes default operating hours (24/7 for weekdays, shorter hours for weekends).
    /// </summary>
    private void InitializeDefaultOperatingHours()
    {
        // Clear any existing operating hours to prevent duplicates
        OperatingHours.Clear();

        // Weekdays: 00:00 - 23:59
        for (int i = 1; i <= 5; i++) // Monday to Friday
        {
            OperatingHours.Add(new OperatingHours(
                (System.DayOfWeek)i, 
                new TimeOnly(0, 0), 
                new TimeOnly(23, 59)
            ));
        }

        // Weekends: 00:00 - 17:00
        OperatingHours.Add(new OperatingHours(System.DayOfWeek.Saturday, new TimeOnly(0, 0), new TimeOnly(17, 0)));
        OperatingHours.Add(new OperatingHours(System.DayOfWeek.Sunday, new TimeOnly(0, 0), new TimeOnly(17, 0)));
    }

    private string GenerateStationCode()
    {
        DateTime timestamp = Id.CreationTime;
        long ticks = timestamp.Ticks;
        long remainder = ticks % 999;
        long stationNumber = remainder + 1;
        
        string prefix = StationType == StationType.AC ? "AC" : "DC";
        return $"{prefix}{stationNumber:D3}";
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

    [BsonElement("city")]
    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    public Location() { }

    public Location(double latitude, double longitude, string city)
    {
        Latitude = latitude;
        Longitude = longitude;
        City = city;
    }

    // Keep backwards compatibility constructor
    public Location(double latitude, double longitude) : this(latitude, longitude, string.Empty)
    {
    }
}
