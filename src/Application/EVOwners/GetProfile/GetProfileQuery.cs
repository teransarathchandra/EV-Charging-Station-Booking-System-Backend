using Application.Abstractions.Messaging;

namespace Application.EVOwners.GetProfile;

public sealed record GetProfileQuery(string NIC) : IQuery<ProfileResponse>;
