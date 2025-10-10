using Application.Abstractions.Authentication;
using Domain.UserRoles;
using Domain.EVOwners;

namespace Infrastructure.Authorization;

// Retrieves the set of permissions associated with the specified role name.

internal sealed class RolePermissionService : IRolePermissionService
{
    public HashSet<string> GetPermissionsForRole(string roleName)
    {
        return roleName switch
        {
            UserRole.RoleNames.Backoffice => new HashSet<string>(Permissions.BackofficePermissions),
            UserRole.RoleNames.StationOperator => new HashSet<string>(Permissions.StationOperatorPermissions),
            EVOwnerRoleNames.EVOwner => new HashSet<string>(Permissions.EVOwnerPermissions),
            _ => new HashSet<string>()
        };
    // Checks if the specified role has the given permission
    }

    public bool RoleHasPermission(string roleName, string permission)
    {
        HashSet<string> rolePermissions = GetPermissionsForRole(roleName);
        return rolePermissions.Contains(permission);
    // Returns a read-only list of all role names.
    }

    public IReadOnlyList<string> GetAllRoles()
    {
        return new List<string>
        {
            UserRole.RoleNames.Backoffice,
            UserRole.RoleNames.StationOperator,
            EVOwnerRoleNames.EVOwner
        };
    // Checks if the provided roleName is a valid role within the system
    }

    public bool IsValidRole(string roleName)
    {
        return GetAllRoles().Contains(roleName);
    }
}