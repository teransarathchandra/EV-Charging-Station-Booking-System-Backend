using MongoDB.Bson;

namespace Application.Abstractions.Authentication;

public interface IUserContext
{
    ObjectId UserId { get; }
    string UserIdentifier { get; }
    string? Role { get; }
    Task<HashSet<string>> GetPermissionsAsync();
    Task<bool> HasPermissionAsync(string permission);
    bool IsEVOwner { get; }
    bool IsBackoffice { get; }
    bool IsStationOperator { get; }
    bool IsAdminUser { get; }
    Task<List<ObjectId>> GetAssignedStationIdsAsync();
    Task<bool> IsAssignedToStationAsync(ObjectId stationId);
}
