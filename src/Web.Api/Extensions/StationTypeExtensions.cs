using Domain.ChargingStations;

namespace Web.Api.Extensions;

// Tries to parse a string into a StationType enum value, returning success status.

internal static class StationTypeExtensions
{
    public static bool TryParseStationType(this string? value, out StationType? stationType)
    {
        stationType = null;
        
        // Checks if the input string is null, empty, or consists only of whitespace characters
        
        if (string.IsNullOrWhiteSpace(value))
        {
            return true; // null/empty is valid for optional parameter
        // Attempts to parse the string 'value' into a StationType enum value, ignoring case.
        }

        if (Enum.TryParse<StationType>(value, ignoreCase: true, out StationType result))
        {
            stationType = result;
            return true;
        }

        return false; // Invalid value
    }
}