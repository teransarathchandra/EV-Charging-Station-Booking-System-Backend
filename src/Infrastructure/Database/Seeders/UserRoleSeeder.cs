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
            UserRole.RoleNames.Backoffice,
            "Back office user with access to system administration functions",
            cancellationToken);

        await SeedUserRoleIfNotExistsAsync(
            UserRole.RoleNames.StationOperator,
            "Station operator with limited access for managing charging station operations",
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