using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;

namespace Application.EVOwners.GetAll;

public sealed record GetAllEVOwnersQuery(
    int Page = 1,
    int Limit = 10,
    string? Search = null,
    string? Status = null,
    string? SortBy = null,
    string? SortOrder = "asc") : IQuery<PaginatedEVOwnerResponse>;

public sealed record PaginatedEVOwnerResponse(
    List<EVOwnerResponse> Data,
    PaginationInfo Pagination);

public sealed record PaginationInfo(
    int Page,
    int Limit,
    int Total,
    int TotalPages,
    bool HasNext,
    bool HasPrev);