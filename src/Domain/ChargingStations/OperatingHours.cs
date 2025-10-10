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

    // Initializes an OperatingHours instance with specified day, start/end times, and open status

    public OperatingHours(System.DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, bool isOpen = true)
    {
        // Checks if the window is open and the start time is on or after the end time
        if (isOpen && startTime >= endTime)
        {
            throw new ArgumentException("Start time must be before end time when the station is open.");
        }

        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        IsOpen = isOpen;
    // Creates an OperatingHours instance representing a closed day for the specified day of the week
    }

    /// <summary>
    /// Creates a closed day (station not operating)
    /// </summary>
    public static OperatingHours CreateClosedDay(System.DayOfWeek dayOfWeek)
    {
        return new OperatingHours(dayOfWeek, TimeOnly.MinValue, TimeOnly.MinValue, false);
    // Creates an OperatingHours instance representing a 24-hour day for the specified day of the week
    }

    /// <summary>
    /// Creates a 24-hour operating day
    /// </summary>
    public static OperatingHours Create24Hour(System.DayOfWeek dayOfWeek)
    {
        return new OperatingHours(dayOfWeek, new TimeOnly(0, 0), new TimeOnly(23, 59));
    // Checks if the specified time is within the operating hours for this day
    }

    /// <summary>
    /// Checks if a given time falls within operating hours for this day
    /// </summary>
    public bool IsTimeWithinOperatingHours(TimeOnly time)
    {
        // Checks if the current state is not open before executing the following block
        if (!IsOpen) 
        {
            return false;
        }
        return time >= StartTime && time <= EndTime;
    // Checks if a given time range is completely within the defined operating hours
    }

    /// <summary>
    /// Checks if a time range falls entirely within operating hours
    /// </summary>
    public bool IsTimeRangeWithinOperatingHours(TimeOnly startTime, TimeOnly endTime)
    {
        // Checks if the resource or window is not open before proceeding
        if (!IsOpen) 
        {
            return false;
        }
        return startTime >= StartTime && endTime <= EndTime;
    }
}