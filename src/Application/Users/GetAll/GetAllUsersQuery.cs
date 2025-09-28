using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Users.GetAll;

public sealed record GetAllUsersQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    string? Role = null,
    bool? IsActive = null,
    string? SortBy = null,
    string? SortOrder = "asc") : IQuery<PaginatedUserResponse>;

public sealed record PaginatedUserResponse(
    List<UserResponse> Data,
    PaginationInfo Pagination);

public sealed record UserResponse
{
    public ObjectId Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public ObjectId RoleId { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime? LastLoginDate { get; init; }
    public int AssignedStationsCount { get; init; }
}

public sealed record PaginationInfo(
    int Page,
    int PageSize,
    int Total,
    int TotalPages,
    bool HasNext,
    bool HasPrev);