using Application.Abstractions.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Database.Seeders;

internal sealed class DatabaseSeeder(
    UserRoleSeeder userRoleSeeder,
    UserSeeder userSeeder,
    ILogger<DatabaseSeeder> logger) : IDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting database seeding...");

        try
        {
            // Seed UserRoles first as Users depend on them
            await userRoleSeeder.SeedAsync(cancellationToken);
            
            // Then seed Users
            await userSeeder.SeedAsync(cancellationToken);
            
            logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during database seeding");
            throw new InvalidOperationException("Database seeding operation failed. See inner exception for details.", ex);
        }
    }
}