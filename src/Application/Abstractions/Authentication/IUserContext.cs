using MongoDB.Bson;

namespace Application.Abstractions.Authentication;

public interface IUserContext
{
    ObjectId UserId { get; }
    string UserIdentifier { get; }
    string UserType { get; }
    bool IsEVOwner { get; }
    bool IsSystemUser { get; }
}
