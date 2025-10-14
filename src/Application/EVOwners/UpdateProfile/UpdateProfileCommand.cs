using Application.Abstractions.Messaging;

namespace Application.EVOwners.UpdateProfile;

public sealed record UpdateProfileCommand(
    string NIC,
    string? Email,
    string? Phone,
    string? FirstName = null,
    string? LastName = null) : ICommand;
