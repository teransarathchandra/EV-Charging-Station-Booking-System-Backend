using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Todos.Delete;

public sealed record DeleteTodoCommand(ObjectId TodoItemId) : ICommand;
