using Application.Abstractions.Messaging;
using Application.Todos.Get;
using MongoDB.Bson;

namespace Application.Todos.GetById;

public sealed record GetTodoByIdQuery(ObjectId TodoItemId) : IQuery<TodoResponse>;
