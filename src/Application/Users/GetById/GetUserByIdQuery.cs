using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Users.GetById;

public sealed record GetUserByIdQuery(ObjectId UserId) : IQuery<UserResponse>;
