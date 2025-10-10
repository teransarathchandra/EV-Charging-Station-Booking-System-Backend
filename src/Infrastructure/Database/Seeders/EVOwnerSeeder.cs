using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Database.Seeders;

// Initializes the EVOwnerSeeder class for seeding EVOwner data into the database.

internal sealed class EVOwnerSeeder(
    IApplicationDbContext context, 
    IPasswordHasher passwordHasher,
    ILogger<EVOwnerSeeder> logger) : IDataSeeder
{
    private static readonly List<SeedEVOwnerData> SeedEVOwners = new()
    {
        new("Teran", "Sarathchandra", "teran8777@gmail.com", "199912345678V", "evowner123", "+94771111111"),
        new("Dulanga", "Wimalagunasekara", "master@dulanga.com", "199823456789V", "evowner123", "+94772222222"),
        new("Prashan", "Samarathunge", "prashansamarathunge@gmail.com", "199734567890V", "evowner123", "+94773333333"),
        new("Yethmi", "Gamage", "yethmigamage@gmail.com", "199845678901V", "evowner123", "+94774444444")
    };

    // Asynchronously seeds initial data into the database or application.

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting EVOwner seeding...");

        // Iterates through each SeedEVOwnerData object in the SeedEVOwners collection.

        foreach (SeedEVOwnerData evOwnerData in SeedEVOwners)
        {
            await SeedEVOwnerIfNotExistsAsync(evOwnerData, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("EVOwner seeding completed successfully. Seeded {EVOwnerCount} customer users", SeedEVOwners.Count);
    // Asynchronously seeds an EV owner in the database if it does not already exist
    }

    private async Task SeedEVOwnerIfNotExistsAsync(SeedEVOwnerData evOwnerData, CancellationToken cancellationToken)
    {
        bool existsByNIC = await context.EVOwners
            .AnyAsync(evo => evo.NIC == evOwnerData.NIC, cancellationToken);

        bool existsByEmail = await context.EVOwners
            .AnyAsync(evo => evo.Email == evOwnerData.Email, cancellationToken);

        // Checks if a user exists by NIC or email before proceeding

        if (existsByNIC || existsByEmail)
        {
            logger.LogDebug("EVOwner with NIC '{NIC}' or email '{Email}' already exists, skipping", 
                evOwnerData.NIC, evOwnerData.Email);
            return;
        }

        string hashedPassword = passwordHasher.Hash(evOwnerData.Password);
        
        logger.LogDebug("Hashed password for {Email}: {HashedPassword}", evOwnerData.Email, hashedPassword);
        
        var evOwner = new EVOwner(
            evOwnerData.NIC,
            evOwnerData.FirstName,
            evOwnerData.LastName,
            evOwnerData.Email,
            evOwnerData.PhoneNumber,
            hashedPassword);

        evOwner.ActivateAccount();

        context.EVOwners.Add(evOwner);
        
        logger.LogInformation("Added EVOwner '{FirstName} {LastName}' with NIC '{NIC}' and email '{Email}'", 
            evOwnerData.FirstName, evOwnerData.LastName, evOwnerData.NIC, evOwnerData.Email);
    }

    private sealed record SeedEVOwnerData(
        string FirstName, 
        string LastName, 
        string Email, 
        string NIC, 
        string Password, 
        string PhoneNumber);
}