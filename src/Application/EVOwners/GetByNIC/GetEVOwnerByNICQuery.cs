using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;

namespace Application.EVOwners.GetByNIC;

public sealed record GetEvOwnerByNicQuery(string NIC) : IQuery<EVOwnerResponse>;