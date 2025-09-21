using MongoDB.Bson;

namespace Application.Abstractions.Authentication;

public interface IUserContext
{
    ObjectId UserId { get; } // For system users
    string UserIdentifier { get; } // NIC for EVOwners, ObjectId for system users  
    string UserType { get; } // "User" or "EVOwner"
    bool IsEVOwner { get; }
    bool IsSystemUser { get; }
}
