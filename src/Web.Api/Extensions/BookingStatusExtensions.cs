using Domain.Bookings;

namespace Web.Api.Extensions;

// Tries to parse a string into a BookingStatus enum value case-insensitively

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
        
        // Checks if the input string is null, empty, or consists only of whitespace characters
        
        if (string.IsNullOrWhiteSpace(value))
        {
            return true; // null/empty is valid for nullable enum
        // Attempts to parse a string value into a BookingStatus enum value, ignoring case.
        }

        if (Enum.TryParse<BookingStatus>(value, ignoreCase: true, out BookingStatus parsedValue))
        {
            result = parsedValue;
            return true;
        }

        return false;
    }
}