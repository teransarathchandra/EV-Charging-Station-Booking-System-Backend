using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerReactivatedDomainEvent(string EVOwnerNIC, ObjectId ReactivatedByUserId) : IDomainEvent;
