using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Database.Seeders;

internal sealed class EVOwnerSeeder(
    IApplicationDbContext context, 
    IPasswordHasher passwordHasher,
    ILogger<EVOwnerSeeder> logger) : IDataSeeder
{
    private static readonly List<SeedEVOwnerData> SeedEVOwners = new()
    {
        new("Prashan", "Samarathunge", "prashansamarathunge@gmail.com", "123456789V", "password", "+94771234567"),
        new("Yethmi", "Gamage", "yethmigamage@gmail.com", "987654321V", "password", "+94777654321")
    };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting EVOwner seeding...");

        foreach (SeedEVOwnerData evOwnerData in SeedEVOwners)
        {
            await SeedEVOwnerIfNotExistsAsync(evOwnerData, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("EVOwner seeding completed successfully. Seeded {EVOwnerCount} customer users", SeedEVOwners.Count);
    }

    private async Task SeedEVOwnerIfNotExistsAsync(SeedEVOwnerData evOwnerData, CancellationToken cancellationToken)
    {
        bool existsByNIC = await context.EVOwners
            .AnyAsync(evo => evo.NIC == evOwnerData.NIC, cancellationToken);

        bool existsByEmail = await context.EVOwners
            .AnyAsync(evo => evo.Email == evOwnerData.Email, cancellationToken);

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