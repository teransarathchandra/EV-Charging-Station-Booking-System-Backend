/*
 * -----------------------------------------------------------
 * File:     BookingStatus.cs
 * Purpose:  Enum defining booking status values for reservation states.
 * Author:   Teran Sarathchandra
 * Date:     21-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Domain.Bookings;

public enum BookingStatus
{
    Pending = 0,
    
    Approved = 1,
    
    Cancelled = 2,
    
    Completed = 3
}
