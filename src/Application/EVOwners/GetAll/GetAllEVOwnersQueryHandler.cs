/*
 * -----------------------------------------------------------
 * File:     GetAllEVOwnersQueryHandler.cs
 * Purpose:  Handles queries for retrieving all EV owners with pagination and filtering.
 * Author:   Dulanga Wimalagunasekara
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Pagination;
using System.Linq.Expressions;

namespace Application.EVOwners.GetAll;

// Handles queries to retrieve all EV owners with pagination from the database

internal sealed class GetAllEVOwnersQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllEVOwnersQuery, PaginatedEVOwnerResponse>
{
    // Defines a case-insensitive dictionary mapping sort keys to expressions for EVOwner properties
    private static readonly Dictionary<string, Expression<Func<EVOwner, object>>> SortMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["FIRSTNAME"] = e => e.FirstName,
        ["LASTNAME"] = e => e.LastName,
        ["EMAIL"] = e => e.Email,
        ["NIC"] = e => e.NIC,
        ["CREATEDDATE"] = e => e.CreatedDate,
        ["ISACTIVE"] = e => e.IsActive
    };

    private static readonly Expression<Func<EVOwner, string>>[] SearchProperties = 
    [
        e => e.FirstName,
        e => e.LastName,
        e => e.Email,
        e => e.NIC
    ];

    // Handles the query to retrieve a paginated list of EV owners asynchronously.

    public async Task<Result<PaginatedEVOwnerResponse>> Handle(GetAllEVOwnersQuery query, CancellationToken cancellationToken)
    {
        IQueryable<EVOwner> queryable = context.EVOwners.AsQueryable();

        // Applies a business-specific status filter if the status query parameter is provided

        // Apply status filter (business-specific filtering)
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            bool isActive = query.Status.Equals("active", StringComparison.OrdinalIgnoreCase);
            queryable = queryable.Where(e => e.IsActive == isActive);
        }

        // Apply search using the generic infrastructure
        queryable = queryable.ApplySearch(query.Search, SearchProperties);

        // Apply sorting using the generic infrastructure
        queryable = queryable.ApplySorting(query.SortBy, query.SortOrder, SortMappings);

        // Create pagination request and apply pagination
        var paginationRequest = new PaginationRequest
        {
            Page = query.Page,
            PageSize = query.Limit
        };

        PagedResponse<EVOwner> pagedResult = await ApplyPaginationAsync(queryable, paginationRequest, cancellationToken);

        // Map to response DTOs
        var evOwnerResponses = pagedResult.Data.Select(evOwner => new EVOwnerResponse
        {
            NIC = evOwner.NIC,
            FirstName = evOwner.FirstName,
            LastName = evOwner.LastName,
            Email = evOwner.Email,
            PhoneNumber = evOwner.PhoneNumber,
            IsActive = evOwner.IsActive,
            CreatedDate = evOwner.CreatedDate,
            DeactivatedDate = evOwner.DeactivatedDate,
            DeactivatedBy = evOwner.DeactivatedBy,
            FullName = evOwner.FullName,
            IsProfileComplete = evOwner.IsProfileComplete()
        }).ToList();

        // Map to the existing response format
        PaginationInfo pagination = new(
            pagedResult.Pagination.Page,
            pagedResult.Pagination.PageSize,
            pagedResult.Pagination.TotalCount,
            pagedResult.Pagination.TotalPages,
            pagedResult.Pagination.HasNext,
            pagedResult.Pagination.HasPrevious);

        PaginatedEVOwnerResponse response = new(evOwnerResponses, pagination);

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
