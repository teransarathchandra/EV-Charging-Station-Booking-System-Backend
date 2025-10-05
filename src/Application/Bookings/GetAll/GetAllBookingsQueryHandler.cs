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
        ["UPDATEDDATE"] = b => b.UpdatedDate ?? DateTime.MinValue,
        ["ID"] = b => b.Id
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

        // Apply search with custom logic to include station name and EV owner name search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string searchTerm = query.Search.ToUpperInvariant();
            
            // Find station IDs that match the search term
            List<ObjectId> matchingStationIds = await context.ChargingStations.AsQueryable()
#pragma warning disable CA1862 // Use the 'StringComparison' method overloads to perform case-insensitive string comparisons
                .Where(s => s.Name.ToUpperInvariant().Contains(searchTerm))
#pragma warning restore CA1862
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            // Find EV Owner NICs that match the search term (by name or NIC)
            List<string> matchingEVOwnerNICs = await context.EVOwners.AsQueryable()
#pragma warning disable CA1862 // Use the 'StringComparison' method overloads to perform case-insensitive string comparisons
                .Where(ev => ev.FirstName.ToUpperInvariant().Contains(searchTerm) ||
                           ev.LastName.ToUpperInvariant().Contains(searchTerm) ||
                           ev.NIC.ToUpperInvariant().Contains(searchTerm))
#pragma warning restore CA1862
                .Select(ev => ev.NIC)
                .ToListAsync(cancellationToken);

            // Apply search to booking fields and include bookings for matching stations and EV owners
#pragma warning disable CA1862 // Use the 'StringComparison' method overloads to perform case-insensitive string comparisons
            queryable = queryable.Where(b => 
                b.EVOwnerNIC.ToUpperInvariant().Contains(searchTerm) ||
                b.Id.ToString().ToUpperInvariant().Contains(searchTerm) ||
                matchingStationIds.Contains(b.ChargingStationId) ||
                matchingEVOwnerNICs.Contains(b.EVOwnerNIC));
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
        
        var stationsDictionary = stations.ToDictionary(s => s.Id, s => new { s.Name, s.StationCode });

        // Get EV Owner information for mapping
        var evOwnerNICs = pagedResult.Data.Select(b => b.EVOwnerNIC).Distinct().ToList();
        List<Domain.EVOwners.EVOwner> evOwners = await context.EVOwners.AsQueryable()
            .Where(ev => evOwnerNICs.Contains(ev.NIC))
            .ToListAsync(cancellationToken);
        
        var evOwnersDictionary = evOwners.ToDictionary(ev => ev.NIC, ev => new { ev.FirstName, ev.LastName });

        // Map to response DTOs
        var bookingResponses = pagedResult.Data.Select(booking => 
        {
            var evOwner = evOwnersDictionary.GetValueOrDefault(booking.EVOwnerNIC);
            string firstName = evOwner?.FirstName ?? "Unknown";
            string lastName = evOwner?.LastName ?? "User";
            string fullName = $"{firstName} {lastName}".Trim();

            var station = stationsDictionary.GetValueOrDefault(booking.ChargingStationId);
            string stationName = station?.Name ?? "Unknown Station";
            string stationCode = station?.StationCode ?? "UNKNOWN";

            return new BookingResponse
            {
                Id = booking.Id.ToString(),
                BookingNumber = booking.BookingNumber,
                EVOwnerNIC = booking.EVOwnerNIC,
                EVOwnerFirstName = firstName,
                EVOwnerLastName = lastName,
                EVOwnerFullName = fullName,
                ChargingStationId = booking.ChargingStationId.ToString(),
                StationCode = stationCode,
                ChargingStationName = stationName,
                BookingDate = booking.BookingDate,
                ReservationDateTime = booking.ReservationDateTime,
                Status = booking.Status,
                QRCode = booking.QRCode,
                CreatedDate = booking.CreatedDate,
                UpdatedDate = booking.UpdatedDate,
                CancelledDate = booking.CancelledDate,
                CancelledBy = booking.CancelledBy?.ToString(),
                CancelledByName = null,
                CancelledByRole = null,
                CancellationReason = booking.CancellationReason,
                CanBeModified = booking.CanBeModified()
            };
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