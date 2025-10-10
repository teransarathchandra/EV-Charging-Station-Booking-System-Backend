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

    [BsonElement("schedule")]
    public List<TimeSlot> Schedule { get; set; }

    [BsonElement("operatingSchedule")]
    public List<DailySchedule> OperatingSchedule { get; set; }

    public ChargingStation()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        Schedule = new List<TimeSlot>();
        OperatingSchedule = new List<DailySchedule>();
        StationCode = string.Empty;
        InitializeDefaultSchedule();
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

    // New constructor without address parameter
    public ChargingStation(string name, Location location, StationType stationType, 
                          int totalSlots, int pricePerHour, ObjectId createdBy) : this()
    {
        Name = name;
        Location = location;
        Address = string.Empty; // Use empty string as default
        StationType = stationType;
        TotalSlots = totalSlots;
        AvailableSlots = totalSlots;
        PricePerHour = pricePerHour;
        CreatedBy = createdBy;
        StationCode = GenerateStationCode();
    }

    // Constructor with operating schedule
    public ChargingStation(string name, Location location, StationType stationType, 
                          int totalSlots, int pricePerHour, ObjectId createdBy, 
                          List<DailySchedule>? operatingSchedule) : this()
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
        
        if (operatingSchedule != null && operatingSchedule.Any())
        {
            OperatingSchedule = operatingSchedule;
            InitializeScheduleFromOperatingHours();
        }
        else
        {
            InitializeDefaultOperatingSchedule();
            InitializeDefaultSchedule();
        }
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

    public void Activate() => IsActive = true;
    
    public void Deactivate() => IsActive = false;

    public bool HasActiveBookings()
    {
        return Schedule.Any(s => !s.IsAvailable && s.BookedBy.HasValue);
    }

    private void InitializeDefaultOperatingSchedule()
    {
        OperatingSchedule = new List<DailySchedule>();
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            OperatingSchedule.Add(new DailySchedule
            {
                DayOfWeek = day,
                IsOpen = true,
                TimeSlots = new List<TimeSlotInfo>
                {
                    new() { StartTime = "09:00", EndTime = "18:00" }
                }
            });
        }
    }

    private void InitializeScheduleFromOperatingHours()
    {
        Schedule.Clear();
        
        foreach (DailySchedule dailySchedule in OperatingSchedule.Where(ds => ds.IsOpen))
        {
            int dayNumber = (int)dailySchedule.DayOfWeek;
            
            foreach (TimeSlotInfo timeSlot in dailySchedule.TimeSlots)
            {
                if (TimeSpan.TryParse(timeSlot.StartTime, System.Globalization.CultureInfo.InvariantCulture, out TimeSpan startTime) && 
                    TimeSpan.TryParse(timeSlot.EndTime, System.Globalization.CultureInfo.InvariantCulture, out TimeSpan endTime))
                {
                    // Create hourly slots within the operating hours
                    for (int hour = startTime.Hours; hour < endTime.Hours; hour++)
                    {
                        Schedule.Add(new TimeSlot
                        {
                            SlotId = $"slot_{dayNumber}_{hour}",
                            StartTime = new DateTime(2024, 1, dayNumber + 1, hour, 0, 0, DateTimeKind.Utc),
                            EndTime = new DateTime(2024, 1, dayNumber + 1, hour + 1, 0, 0, DateTimeKind.Utc),
                            IsAvailable = true
                        });
                    }
                }
            }
        }
    }

    private void InitializeDefaultSchedule()
    {
        // Initialize with basic daily schedule - can be customized later
        for (int day = 0; day < 7; day++)
        {
            for (int hour = 9; hour < 18; hour++)
            {
                Schedule.Add(new TimeSlot
                {
                    SlotId = $"slot_{day}_{hour}",
                    StartTime = new DateTime(2024, 1, day + 1, hour, 0, 0, DateTimeKind.Utc),
                    EndTime = new DateTime(2024, 1, day + 1, hour + 1, 0, 0, DateTimeKind.Utc),
                    IsAvailable = true
                });
            }
        }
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
