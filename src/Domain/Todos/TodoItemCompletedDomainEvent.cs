using MongoDB.Bson;
using SharedKernel;

namespace Domain.Todos;

public sealed record TodoItemCompletedDomainEvent(ObjectId TodoItemId) : IDomainEvent;
