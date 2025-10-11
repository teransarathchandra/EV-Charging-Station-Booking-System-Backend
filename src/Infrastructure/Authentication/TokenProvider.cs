using System.Security.Claims;
using System.Text;
using Application.Abstractions.Authentication;
using Domain.EVOwners;
using Domain.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

// Provides token-related functionality initialized with configuration settings

internal sealed class TokenProvider(IConfiguration configuration) : ITokenProvider
{
    // Creates a new user with the specified role and returns a status message
    public string Create(User user, string roleName)
    {
        var claims = new List<Claim>
        {
            // Standard JWT claims
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new("sub", user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(ClaimTypes.Role, roleName),
            
            // Microsoft claims format (for better compatibility with frontend)
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/nameidentifier", user.Id.ToString()),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/emailaddress", user.Email),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/givenname", user.FirstName),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/surname", user.LastName),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", roleName),
            
            // Custom claims for easier access
            new("firstName", user.FirstName),
            new("lastName", user.LastName),
            new("email", user.Email),
            new("role", roleName),
            new("userId", user.Id.ToString())
        };

        return CreateToken(claims);
    // Creates a new entity or record associated with the specified EVOwner.
    }

    public string Create(EVOwner evOwner)
    {
        var claims = new List<Claim>
        {
            // Standard JWT claims  
            new(ClaimTypes.NameIdentifier, evOwner.NIC),
            new("sub", evOwner.NIC),
            new(ClaimTypes.Name, evOwner.FullName),
            new(ClaimTypes.Email, evOwner.Email),
            new(ClaimTypes.GivenName, evOwner.FirstName),
            new(ClaimTypes.Surname, evOwner.LastName),
            new(ClaimTypes.Role, EVOwnerRoleNames.EVOwner),
            
            // Microsoft claims format (for better compatibility with frontend)
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/nameidentifier", evOwner.NIC),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/emailaddress", evOwner.Email),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/givenname", evOwner.FirstName),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/surname", evOwner.LastName),
            new("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", EVOwnerRoleNames.EVOwner),
            
            // Custom claims for easier access
            new("firstName", evOwner.FirstName),
            new("lastName", evOwner.LastName),
            new("email", evOwner.Email),
            new("role", EVOwnerRoleNames.EVOwner),
            new("userId", evOwner.NIC), // EVOwner uses NIC as ID
            new("phoneNumber", evOwner.PhoneNumber)
        };

        return CreateToken(claims);
    // Creates a JWT token string based on the provided list of claims
    }

    private string CreateToken(List<Claim> claims)
    {
        string secretKey = configuration["Jwt:Secret"]!;
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpirationInMinutes")),
            SigningCredentials = credentials,
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"]
        };

        var handler = new JsonWebTokenHandler();

        string token = handler.CreateToken(tokenDescriptor);

        return token;
    }
}
