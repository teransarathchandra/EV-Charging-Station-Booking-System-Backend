using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;
using SharedKernel.Pagination;
using System.Linq.Expressions;

namespace Application.Bookings.GetAll;

internal sealed class GetAllBookingsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetAllBookingsQuery, PaginatedBookingResponse>
{
    private static readonly Dictionary<string, Expression<Func<Booking, object>>> SortMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["EVOWNERNIC"] = b => b.EVOwnerNIC,
        ["BOOKINGDATE"] = b => b.BookingDate,
        ["RESERVATIONDATETIME"] = b => b.ReservationDateTime,
        ["STATUS"] = b => b.Status,
        ["CREATEDDATE"] = b => b.CreatedDate,
        ["UPDATEDDATE"] = b => b.UpdatedDate ?? DateTime.MinValue
    };

    public async Task<Result<PaginatedBookingResponse>> Handle(GetAllBookingsQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Booking> queryable = context.Bookings.AsQueryable();

        // Apply status filter (business-specific filtering)
        if (query.Status.HasValue)
        {
            queryable = queryable.Where(b => b.Status == query.Status.Value);
        }

        // Apply date range filters
        if (query.FromDate.HasValue)
        {
            queryable = queryable.Where(b => b.ReservationDateTime >= query.FromDate.Value);
        }

        if (query.ToDate.HasValue)
        {
            queryable = queryable.Where(b => b.ReservationDateTime <= query.ToDate.Value);
        }

        // Apply search with custom logic to include station name search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string searchTerm = query.Search.ToUpperInvariant();
            
            // First, find station IDs that match the search term to avoid complex join translation issues
            List<ObjectId> matchingStationIds = await context.ChargingStations.AsQueryable()
#pragma warning disable CA1862 // Use the 'StringComparison' method overloads to perform case-insensitive string comparisons
                .Where(s => s.Name.ToUpperInvariant().Contains(searchTerm))
#pragma warning restore CA1862
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            // Apply search to booking fields and include bookings for matching stations
            // This avoids the complex join that MongoDB EF Core cannot translate
#pragma warning disable CA1862 // Use the 'StringComparison' method overloads to perform case-insensitive string comparisons
            queryable = queryable.Where(b => 
                b.EVOwnerNIC.ToUpperInvariant().Contains(searchTerm) ||
                b.Id.ToString().ToUpperInvariant().Contains(searchTerm) ||
                matchingStationIds.Contains(b.ChargingStationId));
#pragma warning restore CA1862
        }

        // Apply sorting using the generic infrastructure
        queryable = queryable.ApplySorting(query.SortBy, query.SortOrder, SortMappings);

        // Create pagination request and apply pagination
        var paginationRequest = new PaginationRequest
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        PagedResponse<Booking> pagedResult = await ApplyPaginationAsync(queryable, paginationRequest, cancellationToken);

        // Get charging station information for mapping
        var chargingStationIds = pagedResult.Data.Select(b => b.ChargingStationId).Distinct().ToList();
        List<Domain.ChargingStations.ChargingStation> stations = await context.ChargingStations.AsQueryable()
            .Where(cs => chargingStationIds.Contains(cs.Id))
            .ToListAsync(cancellationToken);
        
        var stationsDictionary = stations.ToDictionary(s => s.Id, s => s.Name);

        // Map to response DTOs
        var bookingResponses = pagedResult.Data.Select(booking => new BookingResponse
        {
            Id = booking.Id.ToString(),
            EVOwnerNIC = booking.EVOwnerNIC,
            ChargingStationId = booking.ChargingStationId.ToString(),
            ChargingStationName = stationsDictionary.GetValueOrDefault(booking.ChargingStationId, "Unknown Station"),
            BookingDate = booking.BookingDate,
            ReservationDateTime = booking.ReservationDateTime,
            Status = booking.Status,
            QRCode = booking.QRCode,
            CreatedDate = booking.CreatedDate,
            UpdatedDate = booking.UpdatedDate,
            CancelledDate = booking.CancelledDate,
            CancelledBy = booking.CancelledBy?.ToString(),
            CanBeModified = booking.CanBeModified()
        }).ToList();

        // Map to the existing response format
        PaginationInfo pagination = new(
            pagedResult.Pagination.Page,
            pagedResult.Pagination.PageSize,
            pagedResult.Pagination.TotalCount,
            pagedResult.Pagination.TotalPages,
            pagedResult.Pagination.HasNext,
            pagedResult.Pagination.HasPrevious);

        PaginatedBookingResponse response = new(bookingResponses, pagination);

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