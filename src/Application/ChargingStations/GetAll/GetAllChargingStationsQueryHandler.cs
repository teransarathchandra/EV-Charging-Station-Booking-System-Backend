using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.ChargingStations;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Pagination;
using System.Globalization;
using System.Linq.Expressions;

namespace Application.ChargingStations.GetAll;

internal sealed class GetAllChargingStationsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllChargingStationsQuery, PaginatedChargingStationResponse>
{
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

        // Map to response DTOs with frontend-aligned structure (transform at DTO level)
        var stationResponses = pagedResult.Data.Select(station => new ChargingStationResponse
        {
            Id = station.Id.ToString(),
            Name = station.Name,
            Location = new LocationResponse
            {
                Address = station.Address, // Address is separate from Location object
                City = station.Location.City,
                Latitude = station.Location.Latitude,
                Longitude = station.Location.Longitude
            },
            Type = station.StationType.ToString().ToUpperInvariant(), // Transform to frontend format (fixed CA1308)
            TotalSlots = station.TotalSlots,
            AvailableSlots = station.AvailableSlots,
            PricePerHour = 150m, // Default pricing - configurable later
            Status = station.IsActive ? "active" : "inactive", // Transform bool to string
            Schedule = GenerateScheduleFromTimeSlots(station.Schedule), // Convert TimeSlots to DailySchedule format
            OperatorId = station.CreatedBy.ToString(), // Transform CreatedBy to OperatorId
            CreatedAt = station.CreatedDate, // Transform CreatedDate to CreatedAt
            UpdatedAt = station.CreatedDate // Use CreatedDate as fallback for UpdatedAt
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

    private static List<DailyScheduleResponse> GenerateScheduleFromTimeSlots(List<TimeSlot> timeSlots)
    {
        if (!timeSlots.Any())
        {
            // Return default weekly schedule if none exists
            return GenerateDefaultWeeklySchedule();
        }

        // Group TimeSlots by day and convert to DailySchedule format
        IEnumerable<IGrouping<DayOfWeek, TimeSlot>> groupedByDay = timeSlots
            .GroupBy(ts => ts.StartTime.DayOfWeek)
            .OrderBy(g => g.Key);

        return groupedByDay.Select(dayGroup => new DailyScheduleResponse
        {
            DayOfWeek = dayGroup.Key.ToString(),
            IsOpen = dayGroup.Any(ts => ts.IsAvailable),
            TimeSlots = dayGroup
                .OrderBy(ts => ts.StartTime)
                .Select(ts => new TimeSlotResponse
                {
                    StartTime = ts.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                    EndTime = ts.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture)
                })
                .ToList()
        }).ToList();
    }

    private static List<DailyScheduleResponse> GenerateDefaultWeeklySchedule()
    {
        string[] weekdays = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        
        return weekdays.Select(day => new DailyScheduleResponse
        {
            DayOfWeek = day,
            IsOpen = true,
            TimeSlots = new List<TimeSlotResponse>
            {
                new() { StartTime = "09:00", EndTime = "12:00" },
                new() { StartTime = "13:00", EndTime = "17:00" },
                new() { StartTime = "18:00", EndTime = "21:00" }
            }
        }).ToList();
    }
}