using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Database.Seeders;

internal sealed class UserSeeder(
    IApplicationDbContext context, 
    IPasswordHasher passwordHasher,
    ILogger<UserSeeder> logger) : IDataSeeder
{
    private static readonly List<SeedUserData> SeedUsers = new()
    {
        new("Teran", "Sarathchandra", "teran8777@gmail.com", "password"),
        new("Dulanga", "Wimalagunasekara", "master@dulanga.com", "password"),
        new("Yethmi", "Gamage", "yethmigamage@gmail.com", "password"),
        new("Prashan", "Samarathunge", "prashansamarathunge@gmail.com", "password")
    };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting User seeding...");

        // Get Backoffice role first
        Domain.UserRoles.UserRole? backofficeRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Name == Domain.UserRoles.UserRole.RoleNames.Backoffice, cancellationToken);

        if (backofficeRole is null)
        {
            logger.LogError("Backoffice role not found. Please ensure UserRole seeding runs before User seeding");
            throw new InvalidOperationException("Backoffice role not found. UserRoles must be seeded first.");
        }

        foreach (SeedUserData userData in SeedUsers)
        {
            await SeedUserIfNotExistsAsync(userData, backofficeRole.Id, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("User seeding completed successfully. Seeded {UserCount} backoffice users", SeedUsers.Count);
    }

    private async Task SeedUserIfNotExistsAsync(SeedUserData userData, MongoDB.Bson.ObjectId backofficeRoleId, CancellationToken cancellationToken)
    {
        bool exists = await context.Users
            .AnyAsync(u => u.Email == userData.Email, cancellationToken);

        if (exists)
        {
            logger.LogDebug("User with email '{Email}' already exists, skipping", userData.Email);
            return;
        }

        string hashedPassword = passwordHasher.Hash(userData.Password);
        
        var user = new User(
            userData.FirstName,
            userData.LastName,
            userData.Email,
            backofficeRoleId,
            hashedPassword);

        context.Users.Add(user);
        
        logger.LogInformation("Added User '{FirstName} {LastName}' with email '{Email}'", 
            userData.FirstName, userData.LastName, userData.Email);
    }

    private sealed record SeedUserData(string FirstName, string LastName, string Email, string Password);
}