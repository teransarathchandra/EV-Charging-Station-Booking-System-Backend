using Application.Abstractions.Data;
using Domain.ChargingStations;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace Infrastructure.Database.Seeders;

internal sealed class ChargingStationSeeder(
    IApplicationDbContext context, 
    ILogger<ChargingStationSeeder> logger) : IDataSeeder
{
    private static readonly SeedChargingStationData[] stationsData =
    {
        new("Colombo Fort EV Hub", 6.9271, 79.8612, "No. 45, York Street, Fort, Colombo 01", "Colombo", StationType.DC, 8, 300m),
        new("Independence Square Charging Point", 6.9034, 79.8597, "Independence Square, Cinnamon Gardens, Colombo 07", "Colombo", StationType.AC, 6, 200m),
        new("Galle Face Green Station", 6.9270, 79.8511, "Galle Face Green, Colombo 03", "Colombo", StationType.DC, 10, 350m),
        new("BIA Airport EV Terminal", 7.1807, 79.8842, "Bandaranaike International Airport, Katunayake", "Katunayake", StationType.DC, 12, 400m),
        new("Kandy City Center Hub", 7.2906, 80.6337, "Dalada Veediya, Kandy", "Kandy", StationType.AC, 6, 250m),
        new("Temple of Tooth EV Point", 7.2931, 80.6350, "Sacred Temple Complex, Kandy", "Kandy", StationType.AC, 4, 220m),
        new("Galle Fort Heritage Station", 6.0367, 80.2170, "Church Street, Fort, Galle", "Galle", StationType.DC, 8, 280m),
        new("Negombo Beach Resort Hub", 7.2084, 79.8380, "Lewis Place, Negombo", "Negombo", StationType.AC, 6, 240m),
        new("Jaffna Town Central", 9.6615, 80.0255, "Hospital Road, Jaffna", "Jaffna", StationType.AC, 5, 200m),
        new("Anuradhapura Sacred City", 8.3114, 80.4037, "Sacred City, Anuradhapura", "Anuradhapura", StationType.AC, 4, 180m),
        new("Nuwara Eliya Hill Station", 6.9497, 80.7891, "Queen Elizabeth Drive, Nuwara Eliya", "Nuwara Eliya", StationType.AC, 6, 260m),
        new("Matara Town Center Hub", 5.9549, 80.5550, "Anagarika Dharmapala Mawatha, Matara", "Matara", StationType.DC, 8, 290m),
        new("Batticaloa Lagoon Point", 7.7102, 81.6924, "Trinity College Road, Batticaloa", "Batticaloa", StationType.AC, 4, 210m),
        new("Ratnapura Gem City Station", 6.6828, 80.4126, "Main Street, Ratnapura", "Ratnapura", StationType.AC, 5, 190m),
        new("Trincomalee Harbor Hub", 8.5874, 81.2152, "Dockyard Road, Trincomalee", "Trincomalee", StationType.DC, 6, 270m)
    };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting ChargingStation seeding...");

        // Get the backoffice admin user to use as CreatedBy
        User? adminUser = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == "admin@evcharging.com", cancellationToken);

        if (adminUser is null)
        {
            logger.LogWarning("Backoffice admin user not found. Skipping ChargingStation seeding. Please ensure User seeding runs before ChargingStation seeding");
            return;
        }

        foreach (SeedChargingStationData stationData in stationsData)
        {
            await SeedChargingStationIfNotExistsAsync(stationData, adminUser.Id, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("ChargingStation seeding completed successfully. Seeded {StationCount} charging stations", stationsData.Length);
    }

    private async Task SeedChargingStationIfNotExistsAsync(SeedChargingStationData stationData, ObjectId createdBy, CancellationToken cancellationToken)
    {
        bool exists = await context.ChargingStations
            .AnyAsync(cs => cs.Name == stationData.Name, cancellationToken);

        if (exists)
        {
            logger.LogDebug("ChargingStation with name '{Name}' already exists, skipping", stationData.Name);
            return;
        }

        var location = new Location(stationData.Latitude, stationData.Longitude, stationData.City);
        
        var chargingStation = new ChargingStation(
            stationData.Name,
            location,
            stationData.Address,
            stationData.StationType,
            stationData.TotalSlots,
            stationData.PricePerHour,
            createdBy);

        // Add some default time slots for the charging station (9 AM to 9 PM, 2-hour slots)
        DateTime today = DateTime.UtcNow.Date;
        for (int day = 0; day < 7; day++) // Create slots for next 7 days
        {
            DateTime currentDay = today.AddDays(day);
            for (int hour = 9; hour < 21; hour += 2) // 9 AM to 9 PM, 2-hour intervals
            {
                DateTime startTime = currentDay.AddHours(hour);
                DateTime endTime = startTime.AddHours(2);
                
                var timeSlot = new TimeSlot(startTime, endTime);
                chargingStation.AddTimeSlot(timeSlot);
            }
        }

        context.ChargingStations.Add(chargingStation);
        
        logger.LogInformation("Added ChargingStation '{Name}' at {Address} with {TotalSlots} slots ({StationType})", 
            stationData.Name, stationData.Address, stationData.TotalSlots, stationData.StationType);
    }

    private sealed record SeedChargingStationData(
        string Name,
        double Latitude,
        double Longitude,
        string Address,
        string City,
        StationType StationType,
        int TotalSlots,
        decimal PricePerHour);
}