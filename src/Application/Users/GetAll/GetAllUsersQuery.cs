/*
 * -----------------------------------------------------------
 * File:     GetAllUsersQuery.cs
 * Purpose:  Query for retrieving all users with pagination and filtering.
 * Author:   Prashan Samarathunge
 * Date:     25-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using SharedKernel.Pagination;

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
    public string Id { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public string RoleId { get; init; } = string.Empty;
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
