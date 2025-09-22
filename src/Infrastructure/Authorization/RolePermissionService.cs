using Application.Abstractions.Authentication;
using Domain.UserRoles;
using Domain.EVOwners;

namespace Infrastructure.Authorization;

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
    }

    public bool RoleHasPermission(string roleName, string permission)
    {
        HashSet<string> rolePermissions = GetPermissionsForRole(roleName);
        return rolePermissions.Contains(permission);
    }

    public IReadOnlyList<string> GetAllRoles()
    {
        return new List<string>
        {
            UserRole.RoleNames.Backoffice,
            UserRole.RoleNames.StationOperator,
            EVOwnerRoleNames.EVOwner
        };
    }

    public bool IsValidRole(string roleName)
    {
        return GetAllRoles().Contains(roleName);
    }
}