using Microsoft.AspNetCore.Authorization;

namespace Infrastructure.Authorization;

// Initializes a permission requirement with a specific permission string for authorization purposes

internal sealed class PermissionRequirement : IAuthorizationRequirement
{
    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }

    public string Permission { get; }
}
