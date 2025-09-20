using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Users.Register;

public sealed record RegisterUserCommand(string Email, string Username, string Password)
    : ICommand<ObjectId>;
