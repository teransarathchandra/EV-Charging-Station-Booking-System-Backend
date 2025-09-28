using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Pagination;
using System.Linq.Expressions;

namespace Application.ChargingStations.GetAll;

internal sealed class GetAllChargingStationsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllChargingStationsQuery, PaginatedChargingStationResponse>
{
    private static readonly Dictionary<string, Expression<Func<ChargingStation, object>>> SortMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["NAME"] = cs => cs.Name,
        ["ADDRESS"] = cs => cs.Address,
        ["STATIONTYPE"] = cs => cs.StationType,
        ["TOTALSLOTS"] = cs => cs.TotalSlots,
        ["AVAILABLESLOTS"] = cs => cs.AvailableSlots,
        ["CREATEDDATE"] = cs => cs.CreatedDate,
        ["ISACTIVE"] = cs => cs.IsActive
    };

    private static readonly Expression<Func<ChargingStation, string>>[] SearchProperties = 
    [
        cs => cs.Name,
        cs => cs.Address
    ];

    public async Task<Result<PaginatedChargingStationResponse>> Handle(GetAllChargingStationsQuery query, CancellationToken cancellationToken)
    {
        IQueryable<ChargingStation> queryable = context.ChargingStations.AsQueryable();

        // Apply station type filter (business-specific filtering)
        if (query.StationType.HasValue)
        {
            queryable = queryable.Where(cs => cs.StationType == query.StationType.Value);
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

        // Map to response DTOs
        var stationResponses = pagedResult.Data.Select(station => new ChargingStationResponse
        {
            Id = station.Id.ToString(),
            Name = station.Name,
            Location = station.Location,
            Address = station.Address,
            StationType = station.StationType,
            TotalSlots = station.TotalSlots,
            AvailableSlots = station.AvailableSlots,
            IsActive = station.IsActive,
            CreatedDate = station.CreatedDate,
            CreatedBy = station.CreatedBy.ToString(),
            ActiveBookingsCount = station.Schedule.Count(s => !s.IsAvailable && s.BookedBy.HasValue)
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