using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Reactivate;

public sealed record ReactivateEVOwnerCommand(ObjectId Id, ObjectId ReactivatedByUserId) : ICommand;