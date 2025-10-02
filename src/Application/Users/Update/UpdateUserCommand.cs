using Application.Abstractions.Messaging;

namespace Application.Users.Update;

public sealed record UpdateUserCommand(
    string UserId,
    string Email,
    string FirstName,
    string LastName,
    string RoleId,
    string? Password = null
) : ICommand<bool>;