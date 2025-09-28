using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Pagination;
using System.Linq.Expressions;

namespace Application.Users.GetAll;

internal sealed class GetAllUsersQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllUsersQuery, PaginatedUserResponse>
{
    private static readonly Dictionary<string, Expression<Func<User, object>>> SortMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["FIRSTNAME"] = u => u.FirstName,
        ["LASTNAME"] = u => u.LastName,
        ["EMAIL"] = u => u.Email,
        ["FULLNAME"] = u => u.FirstName + " " + u.LastName,
        ["CREATEDDATE"] = u => u.CreatedDate,
        ["LASTLOGINDATE"] = u => u.LastLoginDate ?? DateTime.MinValue,
        ["ISACTIVE"] = u => u.IsActive
    };

    private static readonly Expression<Func<User, string>>[] SearchProperties = 
    [
        u => u.FirstName,
        u => u.LastName,
        u => u.Email,
        u => u.FirstName + " " + u.LastName // Full name search
    ];

    public async Task<Result<PaginatedUserResponse>> Handle(GetAllUsersQuery query, CancellationToken cancellationToken)
    {
        IQueryable<User> queryable = context.Users.AsQueryable();

        // Apply role filter (business-specific filtering)
        if (!string.IsNullOrWhiteSpace(query.Role))
        {
            // Join with UserRoles to filter by role name
            queryable = queryable.Join(
                context.UserRoles.AsQueryable(),
                user => user.UserRoleId,
                role => role.Id,
                (user, role) => new { User = user, Role = role })
                .Where(joined => joined.Role.Name.Contains(query.Role, StringComparison.OrdinalIgnoreCase))
                .Select(joined => joined.User);
        }

        // Apply active status filter
        if (query.IsActive.HasValue)
        {
            queryable = queryable.Where(u => u.IsActive == query.IsActive.Value);
        }

        // Apply search using the generic infrastructure
        queryable = queryable.ApplySearch(query.Search, SearchProperties);

        // Apply sorting using the generic infrastructure
        queryable = queryable.ApplySorting(query.SortBy, query.SortOrder, SortMappings);

        // Create pagination request and apply pagination
        var paginationRequest = new PaginationRequest
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        PagedResponse<User> pagedResult = await ApplyPaginationAsync(queryable, paginationRequest, cancellationToken);

        // Get all role information for mapping
        var userRoleIds = pagedResult.Data.Select(u => u.UserRoleId).Distinct().ToList();
        IQueryable<Domain.UserRoles.UserRole> allRoles = context.UserRoles.AsQueryable().Where(r => userRoleIds.Contains(r.Id));
        PagedResponse<Domain.UserRoles.UserRole> rolesList = await ApplyPaginationAsync(allRoles, new PaginationRequest { Page = 1, PageSize = 1000 }, cancellationToken);
        
        var rolesDictionary = rolesList.Data.ToDictionary(r => r.Id, r => r.Name);

        // Map to response DTOs
        var userResponses = pagedResult.Data.Select(user => new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            RoleId = user.UserRoleId,
            RoleName = rolesDictionary.GetValueOrDefault(user.UserRoleId, "Unknown"),
            IsActive = user.IsActive,
            CreatedDate = user.CreatedDate,
            LastLoginDate = user.LastLoginDate,
            AssignedStationsCount = user.AssignedStationIds?.Count ?? 0
        }).ToList();

        // Map to the existing response format
        PaginationInfo pagination = new(
            pagedResult.Pagination.Page,
            pagedResult.Pagination.PageSize,
            pagedResult.Pagination.TotalCount,
            pagedResult.Pagination.TotalPages,
            pagedResult.Pagination.HasNext,
            pagedResult.Pagination.HasPrevious);

        PaginatedUserResponse response = new(userResponses, pagination);

        return Result.Success(response);
    }

    private static async Task<PagedResponse<T>> ApplyPaginationAsync<T>(
        IQueryable<T> queryable,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        PaginationRequest validatedRequest = request.GetValidated();
        
        // Get total count before applying pagination
        int totalCount = await queryable.CountAsync(cancellationToken);
        
        // Apply pagination
        List<T> items = await queryable
            .Skip((validatedRequest.Page - 1) * validatedRequest.PageSize)
            .Take(validatedRequest.PageSize)
            .ToListAsync(cancellationToken);
        
        return PagedResponse<T>.Create(items, validatedRequest.Page, validatedRequest.PageSize, totalCount);
    }
}