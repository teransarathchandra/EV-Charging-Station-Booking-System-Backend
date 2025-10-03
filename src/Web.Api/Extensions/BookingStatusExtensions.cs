using Domain.Bookings;

namespace Web.Api.Extensions;

/// <summary>
/// Extension methods for BookingStatus enum parsing
/// </summary>
public static class BookingStatusExtensions
{
    /// <summary>
    /// Tries to parse a string to BookingStatus enum with case-insensitive comparison
    /// </summary>
    /// <param name="value">The string value to parse</param>
    /// <param name="result">The parsed BookingStatus value if successful</param>
    /// <returns>True if parsing was successful, false otherwise</returns>
    public static bool TryParseBookingStatus(this string value, out BookingStatus? result)
    {
        result = null;
        
        if (string.IsNullOrWhiteSpace(value))
        {
            return true; // null/empty is valid for nullable enum
        }

        if (Enum.TryParse<BookingStatus>(value, ignoreCase: true, out BookingStatus parsedValue))
        {
            result = parsedValue;
            return true;
        }

        return false;
    }
}