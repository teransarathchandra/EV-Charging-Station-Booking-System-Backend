namespace Domain.Bookings;

/// <summary>
/// Represents the various states a booking can be in throughout its lifecycle
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Booking has been created but not yet approved
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// Booking has been approved and is ready for use
    /// </summary>
    Approved = 1,
    
    /// <summary>
    /// Booking has been cancelled by user or system
    /// </summary>
    Cancelled = 2,
    
    /// <summary>
    /// Booking has been completed successfully
    /// </summary>
    Completed = 3,
    
    /// <summary>
    /// Booking is currently in progress (charging session active)
    /// </summary>
    InProgress = 4
}
