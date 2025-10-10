using Application.Abstractions.Data;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;

namespace Application.ChargingStations.Services;

// Service for real-time availability checking without pre-generated schedules using dynamic calculations

/// <summary>
/// Service for real-time availability checking without pre-generated schedules.
/// This replaces the massive TimeSlot/Schedule approach with dynamic calculations.
/// </summary>
internal sealed class ChargingStationAvailabilityService(IApplicationDbContext context)
{
    /// <summary>
    /// Gets available physical slots for a station during the specified time range.
    /// Performs real-time conflict checking against existing bookings.
    /// </summary>
    public async Task<List<int>> GetAvailablePhysicalSlotsAsync(
        ObjectId stationId, 
        DateTime startTime, 
        DateTime endTime, 
        CancellationToken cancellationToken = default)
    {
        // Get the station
        ChargingStation? station = await context.ChargingStations
            .FirstOrDefaultAsync(s => s.Id == stationId, cancellationToken);

        // Checks if the station is null or inactive before proceeding

        if (station == null || !station.IsActive)
        {
            return new List<int>();
        // Checks if the specified time range falls within the station's operating hours
        }

        // Check if the time range is within operating hours
        if (!station.IsTimeRangeWithinOperatingHours(startTime, endTime))
        {
            return new List<int>();
        }

        // Find occupied physical slots during the requested time range
        #pragma warning disable IDE0008 // Use explicit type
        List<int> occupiedSlots = await context.Bookings
            .Where(b => b.ChargingStationId == stationId &&
                       b.Status != Domain.Bookings.BookingStatus.Cancelled &&
                       b.ReservationDateTime < endTime &&
                       (b.EndDateTime ?? b.ReservationDateTime.AddMinutes(b.DurationMinutes ?? 60)) > startTime)
            .Select(b => b.EffectivePhysicalSlot)
            .Distinct()
            .ToListAsync(cancellationToken);

        // Return available slots (all station slots minus occupied ones)
        var allSlots = Enumerable.Range(1, station.TotalSlots).ToList();
        #pragma warning restore IDE0008
        return allSlots.Except(occupiedSlots).ToList();
    }

    /// <summary>
    /// Checks if a specific physical slot is available during the time range.
    /// </summary>
    public async Task<bool> IsPhysicalSlotAvailableAsync(
        ObjectId stationId,
        int physicalSlot,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        List<int> availableSlots = await GetAvailablePhysicalSlotsAsync(stationId, startTime, endTime, cancellationToken);
        return availableSlots.Contains(physicalSlot);
    // Checks if the specified station has any active bookings for deactivation purposes
    }

    /// <summary>
    /// Checks if a station has any active bookings (for deactivation logic).
    /// </summary>
    public async Task<bool> HasActiveBookingsAsync(ObjectId stationId, CancellationToken cancellationToken = default)
    {
        DateTime now = DateTime.UtcNow;
        
        return await context.Bookings
            .AnyAsync(b => b.ChargingStationId == stationId &&
                          b.Status != Domain.Bookings.BookingStatus.Cancelled &&
                          b.Status != Domain.Bookings.BookingStatus.Completed &&
                          (b.EndDateTime ?? b.ReservationDateTime.AddMinutes(b.DurationMinutes ?? 60)) > now, cancellationToken);
    }
}