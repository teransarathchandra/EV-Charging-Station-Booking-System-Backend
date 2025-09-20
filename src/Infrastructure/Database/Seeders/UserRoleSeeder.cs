using Application.Abstractions.Data;
using Domain.UserRoles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Database.Seeders;

internal sealed class UserRoleSeeder(IApplicationDbContext context, ILogger<UserRoleSeeder> logger) : IDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting UserRole seeding...");

        await SeedUserRoleIfNotExistsAsync(
            UserRole.RoleNames.Admin,
            "System administrator with full access to all features and user management",
            cancellationToken);

        await SeedUserRoleIfNotExistsAsync(
            UserRole.RoleNames.BackofficeOperator,
            "Back office operator with access to manage charging stations and bookings",
            cancellationToken);

        await SeedUserRoleIfNotExistsAsync(
            UserRole.RoleNames.EVUser,
            "Electric vehicle owner with access to make bookings and manage their account",
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("UserRole seeding completed successfully");
    }

    private async Task SeedUserRoleIfNotExistsAsync(string roleName, string description, CancellationToken cancellationToken)
    {
        bool exists = await context.UserRoles
            .AnyAsync(ur => ur.Name == roleName, cancellationToken);

        if (exists)
        {
            logger.LogDebug("UserRole '{RoleName}' already exists, skipping", roleName);
            return;
        }

        var userRole = new UserRole(roleName, description);
        context.UserRoles.Add(userRole);
        
        logger.LogInformation("Added UserRole '{RoleName}'", roleName);
    }
}