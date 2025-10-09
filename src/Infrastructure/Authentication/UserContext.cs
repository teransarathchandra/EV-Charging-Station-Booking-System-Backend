using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.UserRoles;
using Infrastructure.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using System.Security.Claims;

namespace Infrastructure.Authentication;

internal sealed class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly PermissionProvider _permissionProvider;
    private readonly IApplicationDbContext _context;

    public UserContext(IHttpContextAccessor httpContextAccessor, PermissionProvider permissionProvider, IApplicationDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _permissionProvider = permissionProvider;
        _context = context;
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

    public async Task<List<ObjectId>> GetAssignedStationIdsAsync()
    {
        if (!IsStationOperator)
        {
            return [];
        }

        Domain.Users.User? user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == UserId);

        return user?.AssignedStationIds ?? [];
    }

    public async Task<bool> IsAssignedToStationAsync(ObjectId stationId)
    {
        if (IsBackoffice)
        {
            return true; // Backoffice users have access to all stations
        }

        if (!IsStationOperator)
        {
            return false;
        }

        List<ObjectId> assignedStations = await GetAssignedStationIdsAsync();
        return assignedStations.Contains(stationId);
    }
}
