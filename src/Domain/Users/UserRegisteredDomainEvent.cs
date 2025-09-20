using MongoDB.Bson;
using SharedKernel;

namespace Domain.Users;

public sealed record UserRegisteredDomainEvent(ObjectId UserId) : IDomainEvent;
