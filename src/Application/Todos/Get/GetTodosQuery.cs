using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Todos.Get;

public sealed record GetTodosQuery(ObjectId UserId) : IQuery<List<TodoResponse>>;
