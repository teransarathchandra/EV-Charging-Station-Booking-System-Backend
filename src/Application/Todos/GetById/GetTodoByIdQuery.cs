using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Todos.GetById;

public sealed record GetTodoByIdQuery(ObjectId TodoItemId) : IQuery<TodoResponse>;
