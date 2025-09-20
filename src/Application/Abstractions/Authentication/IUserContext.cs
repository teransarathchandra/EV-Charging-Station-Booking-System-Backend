using MongoDB.Bson;

namespace Application.Abstractions.Authentication;

public interface IUserContext
{
    ObjectId UserId { get; }
}
