using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerRegisteredDomainEvent(ObjectId EVOwnerId) : IDomainEvent;