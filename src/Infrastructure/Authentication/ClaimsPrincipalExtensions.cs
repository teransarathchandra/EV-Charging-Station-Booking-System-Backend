using MongoDB.Bson;
using System.Security.Claims;
using Domain.EVOwners;

namespace Infrastructure.Authentication;

internal static class ClaimsPrincipalExtensions
{
    public static ObjectId GetUserId(this ClaimsPrincipal? principal)
    {
        string? userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        return ObjectId.TryParse(userId, out ObjectId parsedUserId) ?
            parsedUserId :
            throw new ApplicationException("User id is unavailable");
    }
    
    public static string GetUserIdentifier(this ClaimsPrincipal? principal)
    {
        string? identifier = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        return identifier ?? throw new ApplicationException("User identifier is unavailable");
    }
    
    public static string GetUserType(this ClaimsPrincipal? principal)
    {
        string? role = principal?.FindFirstValue(ClaimTypes.Role);
        return role == EVOwnerRoleNames.EVOwner ? EVOwnerRoleNames.EVOwner : "User";
    }
    
    public static bool IsEVOwner(this ClaimsPrincipal? principal)
    {
        return principal?.FindFirstValue(ClaimTypes.Role) == EVOwnerRoleNames.EVOwner;
    }
}
