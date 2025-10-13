using MongoDB.Bson;
using System.Security.Claims;
using Domain.EVOwners;

namespace Infrastructure.Authentication;

// Retrieves the user ID as an ObjectId from the ClaimsPrincipal if available.

internal static class ClaimsPrincipalExtensions
{
    public static ObjectId GetUserId(this ClaimsPrincipal? principal)
    {
        string? userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        return ObjectId.TryParse(userId, out ObjectId parsedUserId) ?
            parsedUserId :
            throw new ApplicationException("User id is unavailable");
    // Retrieves the user identifier from the ClaimsPrincipal if available.
    }
    
    public static string GetUserIdentifier(this ClaimsPrincipal? principal)
    {
        string? identifier = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        return identifier ?? throw new ApplicationException("User identifier is unavailable");
    // Retrieves the user type as a string from the given ClaimsPrincipal.
    }
    
    public static string GetUserType(this ClaimsPrincipal? principal)
    {
        string? role = principal?.FindFirstValue(ClaimTypes.Role);
        return role == EVOwnerRoleNames.EVOwner ? EVOwnerRoleNames.EVOwner : "User";
    // Checks if the ClaimsPrincipal has the EVOwner claim or role.
    }
    
    public static bool IsEVOwner(this ClaimsPrincipal? principal)
    {
        return principal?.FindFirstValue(ClaimTypes.Role) == EVOwnerRoleNames.EVOwner;
    }
}
