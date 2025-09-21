using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerUpdatedDomainEvent(ObjectId EVOwnerId) : IDomainEvent;