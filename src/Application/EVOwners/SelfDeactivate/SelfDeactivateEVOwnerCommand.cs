using Application.Abstractions.Messaging;

namespace Application.EVOwners.SelfDeactivate;

public sealed record SelfDeactivateEVOwnerCommand(string NIC) : ICommand;
