/*
 * -----------------------------------------------------------
 * File:     GetAllChargingStationsQueryHandler.cs
 * Purpose:  Handles queries for retrieving all charging stations with pagination and filtering.
 * Author:   Yethmi Gamage
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Mapster;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Pagination;
using System.Globalization;
using System.Linq.Expressions;

namespace Application.ChargingStations.GetAll;

// Handles queries to retrieve all charging stations with pagination from the database

internal sealed class GetAllChargingStationsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllChargingStationsQuery, PaginatedChargingStationResponse>
{
    // Defines a case-insensitive mapping of sort keys to expressions for ChargingStation properties
    private static readonly Dictionary<string, Expression<Func<ChargingStation, object>>> SortMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["NAME"] = cs => cs.Name,
        ["ADDRESS"] = cs => cs.Address,
        ["STATIONTYPE"] = cs => cs.StationType, // Reverted to original property name
        ["TOTALSLOTS"] = cs => cs.TotalSlots,
        ["AVAILABLESLOTS"] = cs => cs.AvailableSlots,
        ["CREATEDDATE"] = cs => cs.CreatedDate, // Reverted to original property name
        ["ISACTIVE"] = cs => cs.IsActive // Reverted to original property name
    };

    private static readonly Expression<Func<ChargingStation, string>>[] SearchProperties = 
    [
        cs => cs.Name,
        cs => cs.Address
    ];

    // Handles the GetAllChargingStationsQuery to asynchronously retrieve a paginated list of charging stations.

    public async Task<Result<PaginatedChargingStationResponse>> Handle(GetAllChargingStationsQuery query, CancellationToken cancellationToken)
    {
        IQueryable<ChargingStation> queryable = context.ChargingStations.AsQueryable();

        // Apply station type filter if specified in the query

        // Apply station type filter (business-specific filtering)
        if (query.StationType.HasValue)
        {
            queryable = queryable.Where(cs => cs.StationType == query.StationType.Value);
        // Applies a filter based on the active status if specified in the query
        }

        // Apply active status filter
        if (query.IsActive.HasValue)
        {
            queryable = queryable.Where(cs => cs.IsActive == query.IsActive.Value);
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

        PagedResponse<ChargingStation> pagedResult = await ApplyPaginationAsync(queryable, paginationRequest, cancellationToken);

        // Map to response DTOs with simplified operating hours structure
        var stationResponses = pagedResult.Data.Select(station =>
        {
            ChargingStationResponse mappedStation = station.Adapt<ChargingStationResponse>();
            
            // Convert OperatingHours to response format
            var operatingHoursResponse = station.OperatingHours.Select(oh => new OperatingHoursResponse
            {
                DayOfWeek = oh.DayOfWeek.ToString(),
                StartTime = oh.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                EndTime = oh.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                IsOpen = oh.IsOpen
            }).ToList();
            
            return mappedStation with { OperatingHours = operatingHoursResponse };
        }).ToList();

        // Map to the existing response format
        PaginationInfo pagination = new(
            pagedResult.Pagination.Page,
            pagedResult.Pagination.PageSize,
            pagedResult.Pagination.TotalCount,
            pagedResult.Pagination.TotalPages,
            pagedResult.Pagination.HasNext,
            pagedResult.Pagination.HasPrevious);

        PaginatedChargingStationResponse response = new(stationResponses, pagination);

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
