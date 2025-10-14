using Domain.EVOwners;

namespace Application.EVOwners.GetProfile;

public sealed record ProfileResponse
{
    public string Id { get; init; } = string.Empty;
    
    public string Name { get; init; } = string.Empty;
    
    public string Email { get; init; } = string.Empty;
    
    public string? Phone { get; init; }
    
    public string GoogleId { get; init; } = string.Empty;
    
    public string Nic { get; init; } = string.Empty;
    
    public bool Active { get; init; }
    
    public string Role { get; init; } = string.Empty;
    
    public DateTime CreatedAt { get; init; }

    public static ProfileResponse FromEVOwner(EVOwner evOwner)
    {
        Domain.Users.ExternalLogin? googleLogin = evOwner.ExternalLogins?.FirstOrDefault(el => el.Provider == "Google");
        
        return new ProfileResponse
        {
            Id = evOwner.NIC,
            Name = evOwner.FullName,
            Email = evOwner.Email,
            Phone = string.IsNullOrEmpty(evOwner.PhoneNumber) ? null : evOwner.PhoneNumber,
            GoogleId = googleLogin?.ProviderUserId ?? string.Empty,
            Nic = evOwner.NIC,
            Active = evOwner.IsActive,
            Role = "EVOwner",
            CreatedAt = evOwner.CreatedDate
        };
    }
}
