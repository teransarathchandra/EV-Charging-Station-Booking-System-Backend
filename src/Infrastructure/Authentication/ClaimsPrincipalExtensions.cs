using MongoDB.Bson;
using System.Security.Claims;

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
}
