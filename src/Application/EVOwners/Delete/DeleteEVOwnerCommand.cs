using Application.Abstractions.Messaging;

namespace Application.EVOwners.Delete;

public sealed record DeleteEVOwnerCommand(string NIC) : ICommand;
