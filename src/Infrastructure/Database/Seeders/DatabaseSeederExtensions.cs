using Application.Abstractions.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Database.Seeders;

// Asynchronously seeds the database during application startup.

public static class DatabaseSeederExtensions
{
    public static async Task<IHost> SeedDatabaseAsync(this IHost app)
    {
        using IServiceScope scope = app.Services.CreateScope();
        ILoggerFactory loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
        ILogger logger = loggerFactory.CreateLogger("DatabaseSeeding");
        
        try
        {
            logger.LogInformation("Starting database seeding process...");
            
            IDataSeeder seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
            await seeder.SeedAsync();
            
            logger.LogInformation("Database seeding process completed successfully");
        // Handles exceptions that occur within the try block
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw new InvalidOperationException("Database seeding failed. See inner exception for details.", ex);
        }
        
        return app;
    }
}