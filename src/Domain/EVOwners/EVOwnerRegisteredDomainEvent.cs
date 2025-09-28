using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerRegisteredDomainEvent(string EVOwnerNIC) : IDomainEvent;
