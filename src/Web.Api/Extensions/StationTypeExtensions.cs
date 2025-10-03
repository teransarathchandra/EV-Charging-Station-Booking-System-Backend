using Domain.ChargingStations;

namespace Web.Api.Extensions;

internal static class StationTypeExtensions
{
    public static bool TryParseStationType(this string? value, out StationType? stationType)
    {
        stationType = null;
        
        if (string.IsNullOrWhiteSpace(value))
        {
            return true; // null/empty is valid for optional parameter
        }

        if (Enum.TryParse<StationType>(value, ignoreCase: true, out StationType result))
        {
            stationType = result;
            return true;
        }

        return false; // Invalid value
    }
}