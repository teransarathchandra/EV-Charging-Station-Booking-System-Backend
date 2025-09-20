using MongoDB.Bson;
using SharedKernel;

namespace Domain.Todos;

public sealed record TodoItemCreatedDomainEvent(ObjectId TodoItemId) : IDomainEvent;
