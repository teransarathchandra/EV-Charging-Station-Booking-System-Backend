/*
 * -----------------------------------------------------------
 * File:     GetAll.cs
 * Purpose:  Handles HTTP requests for retrieving all EV owners.
 * Author:   Dulanga Wimalagunasekara
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.GetAll;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

// Maps the endpoint to handle retrieving all items or data.

internal sealed class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("evowners", async (
            IQueryHandler<GetAllEVOwnersQuery, PaginatedEVOwnerResponse> handler,
            CancellationToken cancellationToken,
            int page = 1,
            int limit = 10,
            string? search = null,
            string? status = null,
            string? sortBy = null,
            string? sortOrder = "asc") =>
        {
            GetAllEVOwnersQuery query = new(page, limit, search, status, sortBy, sortOrder);

            Result<PaginatedEVOwnerResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("GetAllEVOwners")
        .WithSummary("Get all EV owners")
        .WithDescription("Retrieves a paginated list of EV owners with optional search, status filtering, and sorting")
        .Produces<PaginatedEVOwnerResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .HasPermission(Permissions.EVOwnersRead);
    }
}
