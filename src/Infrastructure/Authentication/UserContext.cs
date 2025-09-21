using Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;

namespace Infrastructure.Authentication;

internal sealed class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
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

    public string UserType =>
        _httpContextAccessor
            .HttpContext?
            .User
            .GetUserType() ??
        throw new ApplicationException("User type is unavailable");

    public bool IsEVOwner =>
        _httpContextAccessor
            .HttpContext?
            .User
            .IsEVOwner() ?? false;

    public bool IsSystemUser => !IsEVOwner;
}
