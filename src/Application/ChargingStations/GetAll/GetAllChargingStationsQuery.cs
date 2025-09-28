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
    public Location Location { get; init; } = new();
    public string Address { get; init; } = string.Empty;
    public StationType StationType { get; init; }
    public int TotalSlots { get; init; }
    public int AvailableSlots { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public int ActiveBookingsCount { get; init; }
}

public sealed record PaginationInfo(
    int Page,
    int PageSize,
    int Total,
    int TotalPages,
    bool HasNext,
    bool HasPrev);