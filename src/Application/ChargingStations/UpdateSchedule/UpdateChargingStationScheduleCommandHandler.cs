/*
 * -----------------------------------------------------------
 * File:     UpdateChargingStationScheduleCommandHandler.cs
 * Purpose:  Handles updating a charging station's operating schedule.
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.ChargingStations.UpdateSchedule;

internal sealed class UpdateChargingStationScheduleCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateChargingStationScheduleCommand>
{
    public async Task<Result> Handle(UpdateChargingStationScheduleCommand command, CancellationToken cancellationToken)
    {
        ChargingStation? chargingStation = await context.ChargingStations
            .Include(cs => cs.OperatingHours)
            .FirstOrDefaultAsync(cs => cs.Id == command.Id, cancellationToken);

        if (chargingStation is null)
        {
            return Result.Failure(
                Error.NotFound("ChargingStation.NotFound", "Charging station not found"));
        }

        List<OperatingHours> operatingHours = MapScheduleToOperatingHours(command.Schedule);
        // Mutate the existing tracked collection so EF issues deletes + inserts (prevents duplicates)
        List<OperatingHours> existing = chargingStation.OperatingHours;
        existing.Clear();
        existing.AddRange(operatingHours);

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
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

            List<TimeSlotInfo> slots = day.TimeSlots ?? new List<TimeSlotInfo>();
            if (slots.Count == 0)
            {
                byDay[dotnetDay] = OperatingHours.Create24Hour(dotnetDay);
                continue;
            }

            static TimeOnly Parse(string time) => TimeOnly.ParseExact(time, "HH:mm", System.Globalization.CultureInfo.InvariantCulture);

            TimeOnly start = slots.Select(s => Parse(s.StartTime)).Min();
            TimeOnly end = slots.Select(s => Parse(s.EndTime)).Max();

            byDay[dotnetDay] = start >= end
                ? OperatingHours.CreateClosedDay(dotnetDay)
                : new OperatingHours(dotnetDay, start, end, true);
        }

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
