using System.Security.Claims;
using System.Text;
using Application.Abstractions.Authentication;
using Domain.EVOwners;
using Domain.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

internal sealed class TokenProvider(IConfiguration configuration) : ITokenProvider
{
    public string Create(User user, string roleName)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Role, roleName),
        };

        return CreateToken(claims);
    }

    public string Create(EVOwner evOwner)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, evOwner.NIC), // Use NIC as primary identifier
            new(JwtRegisteredClaimNames.Email, evOwner.Email),
            new("nic", evOwner.NIC),
            new(ClaimTypes.Role, "EVOwner") // Role claim for authorization
        };

        return CreateToken(claims);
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
