using Infrastructure.Authorization;
using Domain.EVOwners;
using Domain.UserRoles;

namespace Web.Api.Middleware;

public sealed class AuthorizationMiddleware
{
    private readonly RequestDelegate _next;

    public AuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, PermissionProvider permissionProvider)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            await SetupAuthorizationContextAsync(context, permissionProvider);
        }

        await _next(context);
    }

    private async Task SetupAuthorizationContextAsync(HttpContext context, PermissionProvider permissionProvider)
    {
        string? roleName = permissionProvider.GetCurrentUserRole();
        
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
    }
}

public static class AuthorizationContextExtensions
{
    public static string? GetUserRole(this HttpContext context)
    {
        return context.Items["UserRole"] as string;
    }

    public static HashSet<string> GetUserPermissions(this HttpContext context)
    {
        return context.Items["UserPermissions"] as HashSet<string> ?? new HashSet<string>();
    }

    public static bool HasPermission(this HttpContext context, string permission)
    {
        return context.GetUserPermissions().Contains(permission);
    }

    public static bool IsEVOwner(this HttpContext context)
    {
        return context.Items["IsEVOwner"] as bool? ?? false;
    }

    public static bool IsBackoffice(this HttpContext context)
    {
        return context.Items["IsBackoffice"] as bool? ?? false;
    }

    public static bool IsStationOperator(this HttpContext context)
    {
        return context.Items["IsStationOperator"] as bool? ?? false;
    }

    public static bool IsAdminUser(this HttpContext context)
    {
        return context.IsBackoffice() || context.IsStationOperator();
    }
}

public static class AuthorizationMiddlewareExtensions
{
    public static IApplicationBuilder UseRoleBasedAuthorization(this IApplicationBuilder app)
    {
        return app.UseMiddleware<AuthorizationMiddleware>();
    }
}