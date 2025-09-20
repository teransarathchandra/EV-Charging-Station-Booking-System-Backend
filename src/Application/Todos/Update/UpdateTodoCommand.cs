using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Todos.Update;

public sealed record UpdateTodoCommand(
    ObjectId TodoItemId,
    string Description) : ICommand;
