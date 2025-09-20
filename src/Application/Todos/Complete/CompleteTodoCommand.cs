using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Todos.Complete;

public sealed record CompleteTodoCommand(ObjectId TodoItemId) : ICommand;
