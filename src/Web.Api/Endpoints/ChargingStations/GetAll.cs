/*
 * -----------------------------------------------------------
 * File:     GetAll.cs
 * Purpose:  Handles HTTP requests for retrieving all charging stations with pagination and filtering.
 * Author:   Yethmi Gamage
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.ChargingStations.GetAll;
using Domain.ChargingStations;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

// Maps the endpoint to retrieve all items in the application

internal sealed class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("charging-stations", async (
            HttpContext context,
            IQueryHandler<GetAllChargingStationsQuery, PaginatedChargingStationResponse> handler,
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string? sortBy = null,
            string? sortOrder = "asc",
            CancellationToken cancellationToken = default) =>
        {
            // Manual parsing for case-insensitive StationType enum
            string? typeParameter = context.Request.Query["type"];
            // Attempts to parse the station type from the type parameter and checks if parsing was unsuccessful
            if (!typeParameter.TryParseStationType(out StationType? stationType))
            {
                return Results.BadRequest($"Invalid station type: {typeParameter}. Valid values are: AC, DC");
            }

            // Manual parsing for case-insensitive StationStatus enum (status parameter)
            string? statusParameter = context.Request.Query["status"];
            // Attempts to parse the station status from the status parameter and proceeds if successful
            if (!statusParameter.TryParseStationStatus(out StationStatus? stationStatus))
            {
                return Results.BadRequest($"Invalid station status: {statusParameter}. Valid values are: Active, Inactive, Maintenance");
            }

            // Convert StationStatus enum to IsActive boolean for the query
            bool? isActive = stationStatus switch
            {
                StationStatus.Active => true,
                StationStatus.Inactive => false,
                StationStatus.Maintenance => false, // Treat maintenance as inactive
                null => null, // No filter applied
                _ => null // Handle any future enum values
            };

            var query = new GetAllChargingStationsQuery(page, pageSize, search, stationType, isActive, sortBy, sortOrder);

            Result<PaginatedChargingStationResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.ChargingStations)
        .WithName("GetAllChargingStations")
        .WithSummary("Get all charging stations with pagination, search, and filtering")
        .WithDescription("Returns a paginated list of charging stations with support for search by name/address, station type filtering, active status filtering, and sorting")
        .Produces<PaginatedChargingStationResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .HasPermission(Permissions.ChargingStationsRead);
    }
}
