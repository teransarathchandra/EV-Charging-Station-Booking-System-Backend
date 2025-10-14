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

    // Ensures the operating hours collection is always initialised with valid entries.
    public List<OperatingHours> OperatingHours
    {
        get
        {
            if (_operatingHours is null || _operatingHours.Count == 0)
            {
                _operatingHours = CreateDefaultOperatingHours();
            }

            // Remove any null entries that may have slipped in from legacy data.
            _operatingHours.RemoveAll(oh => oh is null);

            if (_operatingHours.Count == 0)
            {
                _operatingHours = CreateDefaultOperatingHours();
            }

            return _operatingHours;
        }
        set => _operatingHours = SanitizeOperatingHours(value);
    }

    public ChargingStation()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        _operatingHours = CreateDefaultOperatingHours();
        StationCode = string.Empty;
    // Initializes a new ChargingStation instance with specified details and default constructor.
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
    // Initializes a new ChargingStation with specified details and default settings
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
    // Sets the operating hours for the charging station based on the provided list
    }

    /// <summary>
    /// Creates operating hours for this charging station.
    /// </summary>
    public void SetOperatingHours(List<OperatingHours> operatingHours)
    {
        // Checks if the operating hours list is null or empty before proceeding
        if (operatingHours == null || !operatingHours.Any())
        {
            throw new ArgumentException("Operating hours cannot be null or empty");
        }

        OperatingHours = operatingHours;
    // Checks if the station is open at the specified date and time
    }

    /// <summary>
    /// Checks if the station is open at a specific date and time.
    /// </summary>
    public bool IsOpenAt(DateTime dateTime)
    {
        // Checks if the current object or process is not active before proceeding
        if (!IsActive) 
        {
            return false;
        }

        System.DayOfWeek dayOfWeek = dateTime.DayOfWeek;
        var timeOnly = TimeOnly.FromDateTime(dateTime);

        OperatingHours operatingHour = OperatingHours.FirstOrDefault(oh => oh.DayOfWeek == dayOfWeek);
        return operatingHour?.IsTimeWithinOperatingHours(timeOnly) ?? false;
    // Checks if the specified time range falls within the operating hours for the given date
    }

    /// <summary>
    /// Checks if a time range is within operating hours for the given date.
    /// </summary>
    public bool IsTimeRangeWithinOperatingHours(DateTime startTime, DateTime endTime)
    {
        // Checks if the current object or process is not active before proceeding
        if (!IsActive) 
        {
            return false;
        // Checks if start and end times are on the same day to ensure valid operating hours comparison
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
    // Activates or enables the associated component or feature.
    }

    public void Activate() => IsActive = true;
    
    // Deactivates the current object or component.
    
    public void Deactivate() => IsActive = false;

    /// <summary>
    /// Ensures owned value objects remain valid for persistence operations.
    /// </summary>
    public void EnsureOwnedCollectionsAreValid()
    {
        NormalizeLocation();
        OperatingHours = _operatingHours ?? new List<OperatingHours>();
    }

    // Sets default operating hours with 24/7 on weekdays and shorter hours on weekends

    /// <summary>
    /// Initializes default operating hours (24/7 for weekdays, shorter hours for weekends).
    /// </summary>
    private string GenerateStationCode()
    {
        DateTime timestamp = Id.CreationTime;
        long ticks = timestamp.Ticks;
        long remainder = ticks % 999;
        long stationNumber = remainder + 1;
        
        string prefix = StationType == StationType.AC ? "AC" : "DC";
        return $"{prefix}{stationNumber:D3}";
    }

    private static List<OperatingHours> CreateDefaultOperatingHours()
    {
        var defaults = new List<OperatingHours>();

        for (int i = 1; i <= 5; i++)
        {
            defaults.Add(new OperatingHours(
                (System.DayOfWeek)i,
                new TimeOnly(0, 0),
                new TimeOnly(23, 59)
            ));
        }

        defaults.Add(new OperatingHours(System.DayOfWeek.Saturday, new TimeOnly(0, 0), new TimeOnly(17, 0)));
        defaults.Add(new OperatingHours(System.DayOfWeek.Sunday, new TimeOnly(0, 0), new TimeOnly(17, 0)));

        return defaults;
    }

    private static List<OperatingHours> SanitizeOperatingHours(IEnumerable<OperatingHours>? operatingHours)
    {
        if (operatingHours is null)
        {
            return CreateDefaultOperatingHours();
        }

        var sanitized = operatingHours
            .Where(oh => oh is not null)
            .ToList();

        if (sanitized.Count == 0)
        {
            return CreateDefaultOperatingHours();
        }

        return NormalizeOperatingHours(sanitized);
    }

    private static List<OperatingHours> NormalizeOperatingHours(List<OperatingHours> operatingHours)
    {
        var byDay = CreateDefaultOperatingHours()
            .ToDictionary(oh => oh.DayOfWeek, oh => oh);

        foreach (OperatingHours operatingHour in operatingHours)
        {
            byDay[operatingHour.DayOfWeek] = operatingHour;
        }

        return byDay
            .OrderBy(pair => pair.Key)
            .Select(pair => pair.Value)
            .ToList();
    }

    private void NormalizeLocation()
    {
        Location ??= new Location();
        Location.City ??= string.Empty;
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

    // Initializes a new instance of the Location class.

    public Location() { }

    // Initializes a Location object with specified latitude, longitude, and city name

    public Location(double latitude, double longitude, string city)
    {
        Latitude = latitude;
        Longitude = longitude;
        City = city;
    // Constructor maintaining backwards compatibility by initializing Location with latitude and longitude only
    }

    // Keep backwards compatibility constructor
    public Location(double latitude, double longitude) : this(latitude, longitude, string.Empty)
    {
    }
}
