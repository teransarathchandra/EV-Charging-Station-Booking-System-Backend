using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerDeletedDomainEvent(string EVOwnerNIC) : IDomainEvent;
