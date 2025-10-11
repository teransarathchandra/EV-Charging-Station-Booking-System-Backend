using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.UserRoles;
using Domain.EVOwners;
using Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Infrastructure.Authorization;

public sealed class PermissionProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IRolePermissionService _rolePermissionService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<PermissionProvider> _logger;

    public PermissionProvider(
        IHttpContextAccessor httpContextAccessor,
        IRolePermissionService rolePermissionService,
        IApplicationDbContext context,
        ILogger<PermissionProvider> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _rolePermissionService = rolePermissionService;
        _context = context;
        _logger = logger;
    // Asynchronously retrieves a set of strings associated with a user ID
    }

    public async Task<HashSet<string>> GetForUserIdAsync()
    {
        ClaimsPrincipal? user = _httpContextAccessor.HttpContext?.User;
        
        // Checks if the user is null or not authenticated
        
        if (user is null || !user.Identity?.IsAuthenticated == true)
        {
            _logger.LogWarning("Attempted to get permissions for unauthenticated user");
            return new HashSet<string>();
        }

        try
        {
            string? roleClaim = user.FindFirstValue(ClaimTypes.Role);
            
            // Checks if the role claim string is null or empty before proceeding
            
            if (string.IsNullOrEmpty(roleClaim))
            {
                _logger.LogWarning("User {UserId} has no role claim", user.GetUserIdentifier());
                return new HashSet<string>();
            // Checks if the role claim matches the owner role name
            }

            if (roleClaim == EVOwnerRoleNames.EVOwner)
            {
                _logger.LogDebug("Getting permissions for EVOwner user");
                return _rolePermissionService.GetPermissionsForRole(EVOwnerRoleNames.EVOwner);
            // Asynchronously retrieves a single UserRole entity matching the specified condition without tracking.
            }

            UserRole? userRole = await _context.UserRoles
                .AsNoTracking()
                .SingleOrDefaultAsync(ur => ur.Name == roleClaim);

            // Checks if the user role is not assigned (null)

            if (userRole is null)
            {
                _logger.LogWarning("User has role claim '{RoleName}' but role not found in database", roleClaim);
                return new HashSet<string>();
            // Checks if the user role is inactive before proceeding
            }

            if (!userRole.IsActive)
            {
                _logger.LogWarning("User has inactive role '{RoleName}'", roleClaim);
                return new HashSet<string>();
            }

            _logger.LogDebug("Getting permissions for user with role '{RoleName}'", roleClaim);
            return _rolePermissionService.GetPermissionsForRole(roleClaim);
        // Handles exceptions that occur within the try block
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting permissions for user");
            return new HashSet<string>();
        // Checks asynchronously if the current user has the specified permission
        }
    }

    public async Task<bool> HasPermissionAsync(string permission)
    {
        HashSet<string> userPermissions = await GetForUserIdAsync();
        return userPermissions.Contains(permission);
    // Retrieves the current user's role as a string, or null if unavailable
    }

    public string? GetCurrentUserRole()
    {
        ClaimsPrincipal? user = _httpContextAccessor.HttpContext?.User;
        
        // Checks if the user is null or not authenticated
        
        if (user is null || !user.Identity?.IsAuthenticated == true)
        {
            return null;
        }

        return user.FindFirstValue(ClaimTypes.Role);
    }
}
