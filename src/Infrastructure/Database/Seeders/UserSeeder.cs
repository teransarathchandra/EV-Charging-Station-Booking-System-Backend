using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace Infrastructure.Database.Seeders;

internal sealed class UserSeeder(
    IApplicationDbContext context, 
    IPasswordHasher passwordHasher,
    ILogger<UserSeeder> logger) : IDataSeeder
{
    private static readonly List<SeedUserData> SeedUsers = new()
    {
        new("Admin", "Backoffice", "admin@evcharging.com", "admin123", Domain.UserRoles.UserRole.RoleNames.Backoffice),
        new("Station", "Manager", "stationmanager@evcharging.com", "station123", Domain.UserRoles.UserRole.RoleNames.StationOperator)
    };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting User seeding...");

        Domain.UserRoles.UserRole? backofficeRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Name == Domain.UserRoles.UserRole.RoleNames.Backoffice, cancellationToken);

        Domain.UserRoles.UserRole? stationOperatorRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Name == Domain.UserRoles.UserRole.RoleNames.StationOperator, cancellationToken);

        if (backofficeRole is null || stationOperatorRole is null)
        {
            logger.LogError("Required roles not found. Please ensure UserRole seeding runs before User seeding");
            throw new InvalidOperationException("Required roles not found. UserRoles must be seeded first.");
        }

        foreach (SeedUserData userData in SeedUsers)
        {
            ObjectId roleId = userData.RoleName switch
            {
                Domain.UserRoles.UserRole.RoleNames.Backoffice => backofficeRole.Id,
                Domain.UserRoles.UserRole.RoleNames.StationOperator => stationOperatorRole.Id,
                _ => throw new InvalidOperationException($"Unknown role: {userData.RoleName}")
            };
            
            await SeedUserIfNotExistsAsync(userData, roleId, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("User seeding completed successfully. Seeded {UserCount} admin users with different roles", SeedUsers.Count);
    }

    private async Task SeedUserIfNotExistsAsync(SeedUserData userData, ObjectId roleId, CancellationToken cancellationToken)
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
            roleId,
            hashedPassword);

        context.Users.Add(user);
        
        logger.LogInformation("Added User '{FirstName} {LastName}' with email '{Email}'", 
            userData.FirstName, userData.LastName, userData.Email);
    }

    private sealed record SeedUserData(string FirstName, string LastName, string Email, string Password, string RoleName);
}