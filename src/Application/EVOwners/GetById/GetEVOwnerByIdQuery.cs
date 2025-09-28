using Application.Abstractions.Messaging;

namespace Application.EVOwners.GetById;

public sealed record GetEVOwnerByIdQuery(string NIC) : IQuery<EVOwnerResponse>;
