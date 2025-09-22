namespace Application.Abstractions.Authentication;

public interface IRolePermissionService
{
    HashSet<string> GetPermissionsForRole(string roleName);
    bool RoleHasPermission(string roleName, string permission);
    IReadOnlyList<string> GetAllRoles();
    bool IsValidRole(string roleName);
}