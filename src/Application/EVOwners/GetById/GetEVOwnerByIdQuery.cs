using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.GetById;

public sealed record GetEVOwnerByIdQuery(ObjectId Id) : IQuery<EVOwnerResponse>;