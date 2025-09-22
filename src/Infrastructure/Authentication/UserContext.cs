using Application.Abstractions.Authentication;
using Domain.UserRoles;
using Infrastructure.Authorization;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using System.Security.Claims;

namespace Infrastructure.Authentication;

internal sealed class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly PermissionProvider _permissionProvider;

    public UserContext(IHttpContextAccessor httpContextAccessor, PermissionProvider permissionProvider)
    {
        _httpContextAccessor = httpContextAccessor;
        _permissionProvider = permissionProvider;
    }

    public ObjectId UserId =>
        _httpContextAccessor
            .HttpContext?
            .User
            .GetUserId() ??
        throw new ApplicationException("User context is unavailable");

    public string UserIdentifier =>
        _httpContextAccessor
            .HttpContext?
            .User
            .GetUserIdentifier() ??
        throw new ApplicationException("User identifier is unavailable");

    public string? Role =>
        _httpContextAccessor
            .HttpContext?
            .User
            .FindFirstValue(ClaimTypes.Role);

    public async Task<HashSet<string>> GetPermissionsAsync()
    {
        return await _permissionProvider.GetForUserIdAsync();
    }

    public async Task<bool> HasPermissionAsync(string permission)
    {
        return await _permissionProvider.HasPermissionAsync(permission);
    }

    public bool IsEVOwner =>
        _httpContextAccessor
            .HttpContext?
            .User
            .IsEVOwner() ?? false;

    public bool IsBackoffice =>
        Role == UserRole.RoleNames.Backoffice;

    public bool IsStationOperator =>
        Role == UserRole.RoleNames.StationOperator;

    public bool IsAdminUser =>
        IsBackoffice || IsStationOperator;
}
