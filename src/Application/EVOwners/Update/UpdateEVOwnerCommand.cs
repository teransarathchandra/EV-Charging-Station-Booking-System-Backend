using Application.Abstractions.Messaging;

namespace Application.EVOwners.Update;

public sealed record UpdateEVOwnerCommand(
    string NIC,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber) : ICommand;