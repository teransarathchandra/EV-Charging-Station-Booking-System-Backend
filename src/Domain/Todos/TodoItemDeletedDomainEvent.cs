using MongoDB.Bson;
using SharedKernel;

namespace Domain.Todos;

public sealed record TodoItemDeletedDomainEvent(ObjectId TodoItemId) : IDomainEvent;
