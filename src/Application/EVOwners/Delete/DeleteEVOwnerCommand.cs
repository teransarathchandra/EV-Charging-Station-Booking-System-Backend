using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Delete;

public sealed record DeleteEVOwnerCommand(ObjectId Id) : ICommand;