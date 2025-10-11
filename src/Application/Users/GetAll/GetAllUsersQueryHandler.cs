/*
 * -----------------------------------------------------------
 * File:     GetAllUsersQueryHandler.cs
 * Purpose:  Handles queries for retrieving all users with pagination and filtering.
 * Author:   Prashan Samarathunge
 * Date:     25-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Pagination;
using System.Linq.Expressions;

namespace Application.Users.GetAll;

// Handles the query to retrieve all users with pagination from the database context

internal sealed class GetAllUsersQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllUsersQuery, PaginatedUserResponse>
{
    // Defines a case-insensitive dictionary mapping sort keys to user property expressions for sorting.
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

    // Handles the GetAllUsersQuery to retrieve a paginated list of users asynchronously.

    public async Task<Result<PaginatedUserResponse>> Handle(GetAllUsersQuery query, CancellationToken cancellationToken)
    {
        IQueryable<User> queryable = context.Users.AsQueryable();

        // Applies the active status filter to the query for improved performance before role filtering

        // Apply active status filter first (before role filter for better performance)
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

        // Get all role information for mapping (get all roles first)
        List<Domain.UserRoles.UserRole> allRoles = await context.UserRoles.AsQueryable().ToListAsync(cancellationToken);
        var rolesDictionary = allRoles.ToDictionary(r => r.Id, r => r.Name);

        // Apply role filter after getting the data (MongoDB EF Core limitation)
        IEnumerable<User> usersWithRoles = pagedResult.Data.AsEnumerable();
        
        // Checks if the 'Role' property of 'query' is not null, empty, or whitespace before proceeding
        
        if (!string.IsNullOrWhiteSpace(query.Role))
        {
            // Filters roles in memory based on case-insensitive role name matching due to MongoDB EF Core limitations
            // Filter by role name in memory since MongoDB EF Core Join is limited
            // Note: Cannot use StringComparison.OrdinalIgnoreCase with MongoDB EF Core
#pragma warning disable CA1862 // Use the 'StringComparison' method overloads to perform case-insensitive string comparisons
            var matchingRoleIds = allRoles
                .Where(r => r.Name.ToUpperInvariant().Contains(query.Role.ToUpperInvariant()))
                .Select(r => r.Id)
#pragma warning restore CA1862
                .ToList();
            
            usersWithRoles = usersWithRoles.Where(u => matchingRoleIds.Contains(u.UserRoleId));
        }

        // Convert to list to avoid multiple enumeration
        var usersWithRolesList = usersWithRoles.ToList();

        // Map to response DTOs
        var userResponses = usersWithRolesList.Select(user => new UserResponse
        {
            Id = user.Id.ToString(),
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            RoleId = user.UserRoleId.ToString(),
            RoleName = rolesDictionary.GetValueOrDefault(user.UserRoleId, "Unknown"),
            IsActive = user.IsActive,
            CreatedDate = user.CreatedDate,
            LastLoginDate = user.LastLoginDate,
            AssignedStationsCount = user.AssignedStationIds?.Count ?? 0
        }).ToList();

        // Adjust pagination if role filter was applied
        int totalAfterRoleFilter = usersWithRolesList.Count;
        PaginationInfo adjustedPagination = new(
            pagedResult.Pagination.Page,
            pagedResult.Pagination.PageSize,
            !string.IsNullOrWhiteSpace(query.Role) ? totalAfterRoleFilter : pagedResult.Pagination.TotalCount,
            !string.IsNullOrWhiteSpace(query.Role) ? (int)Math.Ceiling((double)totalAfterRoleFilter / pagedResult.Pagination.PageSize) : pagedResult.Pagination.TotalPages,
            pagedResult.Pagination.HasNext,
            pagedResult.Pagination.HasPrevious);

        PaginatedUserResponse response = new(userResponses, adjustedPagination);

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
