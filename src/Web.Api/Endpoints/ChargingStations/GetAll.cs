using Application.Abstractions.Messaging;
using Application.ChargingStations.GetAll;
using Domain.ChargingStations;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.ChargingStations;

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
            bool? isActive = null,
            string? sortBy = null,
            string? sortOrder = "asc",
            CancellationToken cancellationToken = default) =>
        {
            // Manual parsing for case-insensitive StationType enum
            string? typeParameter = context.Request.Query["type"];
            if (!typeParameter.TryParseStationType(out StationType? stationType))
            {
                return Results.BadRequest($"Invalid station type: {typeParameter}. Valid values are: AC, DC");
            }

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