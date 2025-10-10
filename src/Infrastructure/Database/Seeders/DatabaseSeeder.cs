using Application.Abstractions.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Database.Seeders;

// Seeds the database with initial data for roles, users, EV owners, charging stations, and bookings asynchronously.

internal sealed class DatabaseSeeder(
    UserRoleSeeder userRoleSeeder,
    UserSeeder userSeeder,
    EVOwnerSeeder evOwnerSeeder,
    ChargingStationSeeder chargingStationSeeder,
    BookingSeeder bookingSeeder,
    ILogger<DatabaseSeeder> logger) : IDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting database seeding...");

        try
        {
            await userRoleSeeder.SeedAsync(cancellationToken);
            
            await userSeeder.SeedAsync(cancellationToken);
            
            await evOwnerSeeder.SeedAsync(cancellationToken);
            
            await chargingStationSeeder.SeedAsync(cancellationToken);
            
            await bookingSeeder.SeedAsync(cancellationToken);
            
            logger.LogInformation("Database seeding completed successfully");
        // Handles exceptions that occur during method execution
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during database seeding");
            throw new InvalidOperationException("Database seeding operation failed. See inner exception for details.", ex);
        }
    }
}