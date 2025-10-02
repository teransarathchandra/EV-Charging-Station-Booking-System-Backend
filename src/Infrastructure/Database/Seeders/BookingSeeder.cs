using Application.Abstractions.Data;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Infrastructure.Database.Seeders;

internal sealed class BookingSeeder(
    IApplicationDbContext context,
    ILogger<BookingSeeder> logger) : IDataSeeder
{
    private static readonly List<SeedBookingData> SeedBookings = new()
    {
        // Past completed bookings (last week)
        new("123456789V", "Colombo Fort EV Hub", -5, 10, 0, BookingStatus.Completed, "QR_COMPLETED_001"),
        new("987654321V", "Independence Square Charging Point", -4, 14, 0, BookingStatus.Completed, "QR_COMPLETED_002"),
        new("123456789V", "Galle Face Green Station", -3, 16, 0, BookingStatus.Completed, "QR_COMPLETED_003"),
        
        // Past cancelled bookings
        new("987654321V", "BIA Airport EV Terminal", -2, 9, 0, BookingStatus.Cancelled, null),
        new("123456789V", "Kandy City Center Hub", -1, 11, 0, BookingStatus.Cancelled, null),
        
        // Current/Today bookings - InProgress
        new("987654321V", "Temple of Tooth EV Point", 0, 13, 0, BookingStatus.InProgress, "QR_INPROGRESS_001"),
        
        // Future approved bookings (next few days)
        new("123456789V", "Galle Fort Heritage Station", 1, 10, 0, BookingStatus.Approved, "QR_APPROVED_001"),
        new("987654321V", "Negombo Beach Resort Hub", 1, 15, 0, BookingStatus.Approved, "QR_APPROVED_002"),
        new("123456789V", "Jaffna Town Central", 2, 9, 0, BookingStatus.Approved, "QR_APPROVED_003"),
        new("987654321V", "Anuradhapura Sacred City", 2, 17, 0, BookingStatus.Approved, "QR_APPROVED_004"),
        
        // Future pending bookings (awaiting approval)
        new("123456789V", "Nuwara Eliya Hill Station", 3, 11, 0, BookingStatus.Pending, null),
        new("987654321V", "Matara Town Center Hub", 4, 13, 0, BookingStatus.Pending, null),
        new("123456789V", "Batticaloa Lagoon Point", 5, 15, 0, BookingStatus.Pending, null),
        new("987654321V", "Ratnapura Gem City Station", 6, 9, 0, BookingStatus.Pending, null),
        new("123456789V", "Trincomalee Harbor Hub", 6, 17, 0, BookingStatus.Pending, null),
    };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting Booking seeding...");

        foreach (SeedBookingData bookingData in SeedBookings)
        {
            await SeedBookingIfNotExistsAsync(bookingData, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Booking seeding completed successfully. Seeded {BookingCount} bookings", SeedBookings.Count);
    }

    private async Task SeedBookingIfNotExistsAsync(SeedBookingData bookingData, CancellationToken cancellationToken)
    {
        // Verify EVOwner exists
        EVOwner? evOwner = await context.EVOwners
            .AsNoTracking()
            .FirstOrDefaultAsync(evo => evo.NIC == bookingData.EVOwnerNIC, cancellationToken);

        if (evOwner is null)
        {
            logger.LogWarning("EVOwner with NIC '{NIC}' not found, skipping booking", bookingData.EVOwnerNIC);
            return;
        }

        // Verify ChargingStation exists
        ChargingStation? chargingStation = await context.ChargingStations
            .AsNoTracking()
            .FirstOrDefaultAsync(cs => cs.Name == bookingData.ChargingStationName, cancellationToken);

        if (chargingStation is null)
        {
            logger.LogWarning("ChargingStation with name '{Name}' not found, skipping booking", bookingData.ChargingStationName);
            return;
        }

        // Calculate reservation date/time
        DateTime baseDate = DateTime.UtcNow.Date;
        DateTime reservationDateTime = baseDate.AddDays(bookingData.DaysOffset).AddHours(bookingData.Hour).AddMinutes(bookingData.Minute);
        
        // For past bookings, set booking date accordingly
        DateTime bookingDate = bookingData.DaysOffset < 0 
            ? reservationDateTime.AddDays(-1) // Booked day before reservation for past bookings
            : DateTime.UtcNow; // Current time for future bookings

        // Check if similar booking already exists (same EVOwner, Station, and similar time)
        bool existingSimilarBooking = await context.Bookings
            .AnyAsync(b => b.EVOwnerNIC == bookingData.EVOwnerNIC && 
                          b.ChargingStationId == chargingStation.Id &&
                          b.ReservationDateTime.Date == reservationDateTime.Date &&
                          Math.Abs((b.ReservationDateTime - reservationDateTime).TotalHours) < 2, 
                     cancellationToken);

        if (existingSimilarBooking)
        {
            logger.LogDebug("Similar booking already exists for EVOwner '{NIC}' at station '{StationName}' on {Date}, skipping", 
                bookingData.EVOwnerNIC, bookingData.ChargingStationName, reservationDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            return;
        }

        var booking = new Booking(bookingData.EVOwnerNIC, chargingStation.Id, reservationDateTime)
        {
            BookingDate = bookingDate,
            Status = bookingData.Status
        };

        // Set additional properties based on status
        switch (bookingData.Status)
        {
            case BookingStatus.Approved:
            case BookingStatus.InProgress:
            case BookingStatus.Completed:
                booking.QRCode = bookingData.QRCode;
                booking.UpdatedDate = bookingDate.AddHours(1); // Approved 1 hour after booking
                break;
                
            case BookingStatus.Cancelled:
                booking.CancelledDate = bookingDate.AddHours(2); // Cancelled 2 hours after booking
                booking.UpdatedDate = booking.CancelledDate;
                // Set cancelled by the user themselves (would need user ID, but using EVOwner for simplicity)
                break;
        }

        // For completed bookings, set completion time
        if (bookingData.Status == BookingStatus.Completed)
        {
            booking.UpdatedDate = reservationDateTime.AddHours(2); // Completed 2 hours after start time
        }

        context.Bookings.Add(booking);
        
        logger.LogInformation("Added booking for EVOwner '{NIC}' at station '{StationName}' on {ReservationDate} with status {Status}", 
            bookingData.EVOwnerNIC, bookingData.ChargingStationName, reservationDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), bookingData.Status);
    }

    private sealed record SeedBookingData(
        string EVOwnerNIC,
        string ChargingStationName,
        int DaysOffset, // Days from today (negative for past, positive for future)
        int Hour,       // Hour of the day (24-hour format)
        int Minute,     // Minute of the hour
        BookingStatus Status,
        string? QRCode);
}