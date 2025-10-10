/*
 * -----------------------------------------------------------
 * File:     GetAllBookingsQuery.cs
 * Purpose:  Query for retrieving all bookings with pagination and filtering.
 * Author:   Teran Sarathchandra
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Domain.Bookings;

namespace Application.Bookings.GetAll;

public sealed record GetAllBookingsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    BookingStatus? Status = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    string? SortBy = null,
    string? SortOrder = "desc") : IQuery<PaginatedBookingResponse>;

public sealed record PaginatedBookingResponse(
    List<BookingResponse> Data,
    PaginationInfo Pagination);

public sealed record BookingResponse
{
    public string Id { get; init; } = string.Empty;
    public string BookingNumber { get; init; } = string.Empty;
    public string EVOwnerNIC { get; init; } = string.Empty;
    public string EVOwnerFirstName { get; init; } = string.Empty;
    public string EVOwnerLastName { get; init; } = string.Empty;
    public string EVOwnerFullName { get; init; } = string.Empty;
    public string ChargingStationId { get; init; } = string.Empty;
    public string StationCode { get; init; } = string.Empty;
    public string ChargingStationName { get; init; } = string.Empty;
    public DateTime BookingDate { get; init; }
    public DateTime ReservationDateTime { get; init; }
    public BookingStatus Status { get; init; }
    public string? QRCode { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime? UpdatedDate { get; init; }
    public DateTime? CancelledDate { get; init; }
    public string? CancelledBy { get; init; }
    public string? CancelledByName { get; init; }
    public string? CancelledByRole { get; init; }
    public string? CancellationReason { get; init; }
    public bool CanBeModified { get; init; }
}

public sealed record PaginationInfo(
    int Page,
    int PageSize,
    int Total,
    int TotalPages,
    bool HasNext,
    bool HasPrev);
