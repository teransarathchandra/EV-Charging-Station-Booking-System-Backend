using Domain.ChargingStations;

namespace Web.Api.Extensions;

// Tries to parse a string into a StationStatus enum value, returning true if successful.

internal static class StationStatusExtensions
{
    public static bool TryParseStationStatus(this string? value, out StationStatus? stationStatus)
    {
        stationStatus = null;
        
        // Checks if the input string is null, empty, or consists only of whitespace characters
        
        if (string.IsNullOrWhiteSpace(value))
        {
            return true; // null/empty is valid for optional parameter
        // Attempts to parse the string 'value' into a StationStatus enum value, ignoring case.
        }

        if (Enum.TryParse<StationStatus>(value, ignoreCase: true, out StationStatus result))
        {
            stationStatus = result;
            return true;
        }

        return false; // Invalid value
    }
}