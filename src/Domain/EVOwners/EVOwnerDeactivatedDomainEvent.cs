using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerDeactivatedDomainEvent(ObjectId EVOwnerId, ObjectId DeactivatedByUserId) : IDomainEvent;