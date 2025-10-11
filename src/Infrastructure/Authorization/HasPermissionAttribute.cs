using Microsoft.AspNetCore.Authorization;

namespace Infrastructure.Authorization;

// Defines a custom attribute to specify required permissions for classes or methods for authorization purposes

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission)
        : base(permission)
    {
    }
}
