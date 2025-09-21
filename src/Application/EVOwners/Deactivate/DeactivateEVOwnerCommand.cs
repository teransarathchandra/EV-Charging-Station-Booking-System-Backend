using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Deactivate;

public sealed record DeactivateEVOwnerCommand(ObjectId Id, ObjectId DeactivatedByUserId) : ICommand;