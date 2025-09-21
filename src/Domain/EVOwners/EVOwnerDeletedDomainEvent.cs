using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerDeletedDomainEvent(ObjectId EVOwnerId) : IDomainEvent;