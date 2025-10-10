/*
 * -----------------------------------------------------------
 * File:     GetAllChargingStationsQuery.cs
 * Purpose:  Query for retrieving all charging stations with pagination and filtering.
 * Author:   Yethmi Gamage
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.ChargingStations;

namespace Application.ChargingStations.GetAll;

public sealed record GetAllChargingStationsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    StationType? StationType = null,
    bool? IsActive = null,
    string? SortBy = null,
    string? SortOrder = "asc") : IQuery<PaginatedChargingStationResponse>;

public sealed record PaginatedChargingStationResponse(
    List<ChargingStationResponse> Data,
    PaginationInfo Pagination);

public sealed record ChargingStationResponse
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public LocationResponse Location { get; init; } = new();
    public string Type { get; init; } = string.Empty; // Changed from StationType to string
    public int TotalSlots { get; init; }
    public int AvailableSlots { get; init; }
    public int PricePerHour { get; init; }
    public string Status { get; init; } = string.Empty; // Changed from IsActive bool
    public List<DailyScheduleResponse> Schedule { get; init; } = new(); // Added field
    public string? OperatorId { get; init; } // Changed from CreatedBy
    public DateTime CreatedAt { get; init; } // Changed from CreatedDate
    public DateTime UpdatedAt { get; init; } // Added field
}

public sealed record LocationResponse
{
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}

public sealed record DailyScheduleResponse
{
    public string DayOfWeek { get; init; } = string.Empty;
    public bool IsOpen { get; init; }
    public List<TimeSlotResponse> TimeSlots { get; init; } = new();
}

public sealed record TimeSlotResponse
{
    public string StartTime { get; init; } = string.Empty;
    public string EndTime { get; init; } = string.Empty;
}

public sealed record PaginationInfo(
    int Page,
    int PageSize,
    int Total,
    int TotalPages,
    bool HasNext,
    bool HasPrev);
