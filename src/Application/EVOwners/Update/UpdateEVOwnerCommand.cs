using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Update;

public sealed record UpdateEVOwnerCommand(
    ObjectId Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber) : ICommand;