namespace Domain.ChargingStations;

/// <summary>
/// Represents the operating hours for a charging station on a specific day of the week.
/// This value object replaces the massive TimeSlot schedule generation approach.
/// </summary>
public sealed class OperatingHours
{
    /// <summary>
    /// Day of the week using standard .NET DayOfWeek enum (0 = Sunday, 1 = Monday, ..., 6 = Saturday)
    /// </summary>
    public System.DayOfWeek DayOfWeek { get; init; }

    /// <summary>
    /// Opening time for this day (e.g., 06:00)
    /// </summary>
    public TimeOnly StartTime { get; init; }

    /// <summary>
    /// Closing time for this day (e.g., 22:00)
    /// </summary>
    public TimeOnly EndTime { get; init; }

    /// <summary>
    /// Whether the station is open on this day
    /// </summary>
    public bool IsOpen { get; init; }

    public OperatingHours(System.DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, bool isOpen = true)
    {
        if (isOpen && startTime >= endTime)
        {
            throw new ArgumentException("Start time must be before end time when the station is open.");
        }

        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        IsOpen = isOpen;
    }

    /// <summary>
    /// Creates a closed day (station not operating)
    /// </summary>
    public static OperatingHours CreateClosedDay(System.DayOfWeek dayOfWeek)
    {
        return new OperatingHours(dayOfWeek, TimeOnly.MinValue, TimeOnly.MinValue, false);
    }

    /// <summary>
    /// Creates a 24-hour operating day
    /// </summary>
    public static OperatingHours Create24Hour(System.DayOfWeek dayOfWeek)
    {
        return new OperatingHours(dayOfWeek, new TimeOnly(0, 0), new TimeOnly(23, 59));
    }

    /// <summary>
    /// Checks if a given time falls within operating hours for this day
    /// </summary>
    public bool IsTimeWithinOperatingHours(TimeOnly time)
    {
        if (!IsOpen) 
        {
            return false;
        }
        return time >= StartTime && time <= EndTime;
    }

    /// <summary>
    /// Checks if a time range falls entirely within operating hours
    /// </summary>
    public bool IsTimeRangeWithinOperatingHours(TimeOnly startTime, TimeOnly endTime)
    {
        if (!IsOpen) 
        {
            return false;
        }
        return startTime >= StartTime && endTime <= EndTime;
    }
}