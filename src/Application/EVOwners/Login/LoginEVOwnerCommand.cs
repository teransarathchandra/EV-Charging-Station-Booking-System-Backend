using Application.Abstractions.Messaging;

namespace Application.EVOwners.Login;

public sealed record LoginEVOwnerCommand(string Email, string Password) : ICommand<string>;