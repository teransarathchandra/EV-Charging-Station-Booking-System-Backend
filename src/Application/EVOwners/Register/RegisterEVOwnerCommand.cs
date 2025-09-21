using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Register;

public sealed record RegisterEVOwnerCommand(
    string NIC,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Password)
    : ICommand<ObjectId>;