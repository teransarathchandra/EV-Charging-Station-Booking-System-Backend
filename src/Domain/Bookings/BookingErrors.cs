/*
 * -----------------------------------------------------------
 * File:     BookingErrors.cs
 * Purpose:  Defines domain errors for booking-related operations.
 * Author:   Teran Sarathchandra
 * Date:     21-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using SharedKernel;

namespace Domain.Bookings;

public static class BookingErrors
{
    public static readonly Error Unauthorized = Error.Forbidden(
        "Bookings.Unauthorized",
        "You are not authorized to access this booking data");
}
