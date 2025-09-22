using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerDeactivatedDomainEvent(string EVOwnerNIC, ObjectId DeactivatedByUserId) : IDomainEvent;
