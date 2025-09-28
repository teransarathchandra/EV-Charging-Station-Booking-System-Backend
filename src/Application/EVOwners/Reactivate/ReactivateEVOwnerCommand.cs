using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Reactivate;

public sealed record ReactivateEVOwnerCommand(string NIC, ObjectId ReactivatedByUserId) : ICommand;
