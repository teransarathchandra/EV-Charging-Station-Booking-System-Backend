/*
 * -----------------------------------------------------------
 * File:     CreateChargingStationCommandHandler.cs
 * Purpose:  Handles commands for creating new charging stations.
 * Author:   Yethmi Gamage
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using MongoDB.Bson;
using SharedKernel;

namespace Application.ChargingStations.Create;

// Handles the creation of a new charging station and returns its ObjectId.

internal sealed class CreateChargingStationCommandHandler(
    IApplicationDbContext context)
    : ICommandHandler<CreateChargingStationCommand, ObjectId>
{
    public async Task<Result<ObjectId>> Handle(CreateChargingStationCommand command, CancellationToken cancellationToken)
    {
        // Use the city provided from the frontend (already detected via Google Places API)
        string city = !string.IsNullOrWhiteSpace(command.City) ? command.City : "Unknown City";

        Location location = new(command.Latitude, command.Longitude, city);
        
        ChargingStation chargingStation = new(
            command.Name,
            location,
            command.StationType,
            command.TotalSlots,
            command.PricePerHour,
            command.CreatedBy);

        // If a schedule is provided, map it to OperatingHours
        if (command.Schedule is not null && command.Schedule.Count > 0)
        {
            List<OperatingHours> operatingHours = MapScheduleToOperatingHours(command.Schedule);
            chargingStation.SetOperatingHours(operatingHours);
        }

        context.ChargingStations.Add(chargingStation);

        await context.SaveChangesAsync(cancellationToken);

        return chargingStation.Id;
    }

    private static List<OperatingHours> MapScheduleToOperatingHours(List<DailySchedule> schedule)
    {
        var byDay = new Dictionary<System.DayOfWeek, OperatingHours>();

        foreach (DailySchedule day in schedule)
        {
            System.DayOfWeek dotnetDay = day.DayOfWeek switch
            {
                Domain.ChargingStations.DayOfWeek.MONDAY => System.DayOfWeek.Monday,
                Domain.ChargingStations.DayOfWeek.TUESDAY => System.DayOfWeek.Tuesday,
                Domain.ChargingStations.DayOfWeek.WEDNESDAY => System.DayOfWeek.Wednesday,
                Domain.ChargingStations.DayOfWeek.THURSDAY => System.DayOfWeek.Thursday,
                Domain.ChargingStations.DayOfWeek.FRIDAY => System.DayOfWeek.Friday,
                Domain.ChargingStations.DayOfWeek.SATURDAY => System.DayOfWeek.Saturday,
                Domain.ChargingStations.DayOfWeek.SUNDAY => System.DayOfWeek.Sunday,
                _ => System.DayOfWeek.Monday
            };

            if (!day.IsOpen)
            {
                byDay[dotnetDay] = OperatingHours.CreateClosedDay(dotnetDay);
                continue;
            }

            // Combine provided timeslots to a single continuous window (min start -> max end)
            List<TimeSlotInfo> slots = day.TimeSlots ?? new List<TimeSlotInfo>();
            if (slots.Count == 0)
            {
                byDay[dotnetDay] = OperatingHours.Create24Hour(dotnetDay);
                continue;
            }

            static TimeOnly Parse(string time) => TimeOnly.ParseExact(time, "HH:mm", System.Globalization.CultureInfo.InvariantCulture);

            TimeOnly start = slots.Select(s => Parse(s.StartTime)).Min();
            TimeOnly end = slots.Select(s => Parse(s.EndTime)).Max();

            // If start >= end, mark day as closed to avoid invalid window exception
            byDay[dotnetDay] = start >= end
                ? OperatingHours.CreateClosedDay(dotnetDay)
                : new OperatingHours(dotnetDay, start, end, true);
        }

        // Ensure all 7 days exist
        foreach (System.DayOfWeek d in Enum.GetValues<System.DayOfWeek>())
        {
            if (!byDay.ContainsKey(d))
            {
                byDay[d] = OperatingHours.CreateClosedDay(d);
            }
        }

        return byDay.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList();
    }
}
