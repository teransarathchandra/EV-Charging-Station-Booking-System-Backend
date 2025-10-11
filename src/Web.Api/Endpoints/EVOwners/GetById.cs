/*
 * -----------------------------------------------------------
 * File:     GetById.cs
 * Purpose:  Handles HTTP requests for retrieving an EV owner by ID.
 * Author:   Dulanga Wimalagunasekara
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

// Defines an endpoint for retrieving an entity by its ID within the application.

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("evowners/{nic}", async (
            string nic,
            IQueryHandler<GetEVOwnerByIdQuery, EVOwnerResponse> handler) =>
        {
            var query = new GetEVOwnerByIdQuery(nic);
            
            Result<EVOwnerResponse> result = await handler.Handle(query, CancellationToken.None);
            
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("GetEVOwnerById")
        .WithSummary("Get EV owner by NIC")
        .WithDescription("Retrieves a specific EV owner by their National Identity Card (NIC) number")
        .Produces<EVOwnerResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.EVOwnersRead);
    }
}
