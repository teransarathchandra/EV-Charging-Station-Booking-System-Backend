using Application.Abstractions.Messaging;

namespace Application.Users.Activate;

public sealed record ActivateUserCommand(string UserId) : ICommand<bool>;