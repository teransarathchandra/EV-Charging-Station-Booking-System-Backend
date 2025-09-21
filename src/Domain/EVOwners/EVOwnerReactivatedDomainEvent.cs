using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerReactivatedDomainEvent(ObjectId EVOwnerId, ObjectId ReactivatedByUserId) : IDomainEvent;