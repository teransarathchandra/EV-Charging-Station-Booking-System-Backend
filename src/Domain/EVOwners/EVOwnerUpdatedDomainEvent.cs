using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerUpdatedDomainEvent(string EVOwnerNIC) : IDomainEvent;
