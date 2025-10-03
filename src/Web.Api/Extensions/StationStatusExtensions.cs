using Domain.ChargingStations;

namespace Web.Api.Extensions;

internal static class StationStatusExtensions
{
    public static bool TryParseStationStatus(this string? value, out StationStatus? stationStatus)
    {
        stationStatus = null;
        
        if (string.IsNullOrWhiteSpace(value))
        {
            return true; // null/empty is valid for optional parameter
        }

        if (Enum.TryParse<StationStatus>(value, ignoreCase: true, out StationStatus result))
        {
            stationStatus = result;
            return true;
        }

        return false; // Invalid value
    }
}