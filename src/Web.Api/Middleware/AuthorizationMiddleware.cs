using Infrastructure.Authorization;
using Domain.EVOwners;
using Domain.UserRoles;

namespace Web.Api.Middleware;

public sealed class AuthorizationMiddleware
{
    private readonly RequestDelegate _next;

    // Initializes the AuthorizationMiddleware with the next delegate in the request pipeline

    public AuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    // Asynchronously handles the HTTP request with permission validation.
    }

    public async Task InvokeAsync(HttpContext context, PermissionProvider permissionProvider)
    {
        // Checks if the current user is authenticated before proceeding
        if (context.User.Identity?.IsAuthenticated == true)
        {
            await SetupAuthorizationContextAsync(context, permissionProvider);
        }

        await _next(context);
    // Sets up the authorization context asynchronously using the provided permission provider.
    }

    private async Task SetupAuthorizationContextAsync(HttpContext context, PermissionProvider permissionProvider)
    {
        string? roleName = permissionProvider.GetCurrentUserRole();
        
        // Checks if the roleName string is null or empty before proceeding
        
        if (string.IsNullOrEmpty(roleName))
        {
            return;
        }

        HashSet<string> userPermissions = await permissionProvider.GetForUserIdAsync();
        
        context.Items["UserRole"] = roleName;
        context.Items["UserPermissions"] = userPermissions;
        context.Items["IsEVOwner"] = roleName == EVOwnerRoleNames.EVOwner;
        context.Items["IsBackoffice"] = roleName == UserRole.RoleNames.Backoffice;
        context.Items["IsStationOperator"] = roleName == UserRole.RoleNames.StationOperator;
    // Retrieves the user role from the HttpContext in an extension method.
    }
}

public static class AuthorizationContextExtensions
{
    public static string? GetUserRole(this HttpContext context)
    {
        return context.Items["UserRole"] as string;
    // Retrieves the set of permissions assigned to the current user from the HTTP context
    }

    public static HashSet<string> GetUserPermissions(this HttpContext context)
    {
        return context.Items["UserPermissions"] as HashSet<string> ?? new HashSet<string>();
    // Checks if the current HTTP context has the specified permission
    }

    public static bool HasPermission(this HttpContext context, string permission)
    {
        return context.GetUserPermissions().Contains(permission);
    // Checks if the current HTTP context belongs to the EVOwner.
    }

    public static bool IsEVOwner(this HttpContext context)
    {
        return context.Items["IsEVOwner"] as bool? ?? false;
    // Checks if the current HTTP context corresponds to a backoffice environment
    }

    public static bool IsBackoffice(this HttpContext context)
    {
        return context.Items["IsBackoffice"] as bool? ?? false;
    // Checks if the current user in the HttpContext has station operator privileges
    }

    public static bool IsStationOperator(this HttpContext context)
    {
        return context.Items["IsStationOperator"] as bool? ?? false;
    // Checks if the current user has administrative privileges in the HTTP context
    }

    public static bool IsAdminUser(this HttpContext context)
    {
        return context.IsBackoffice() || context.IsStationOperator();
    // Extension method to add role-based authorization middleware to the application pipeline
    }
}

public static class AuthorizationMiddlewareExtensions
{
    public static IApplicationBuilder UseRoleBasedAuthorization(this IApplicationBuilder app)
    {
        return app.UseMiddleware<AuthorizationMiddleware>();
    }
}