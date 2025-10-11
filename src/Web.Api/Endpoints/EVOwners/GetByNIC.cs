/*
 * -----------------------------------------------------------
 * File:     GetByNIC.cs
 * Purpose:  Handles HTTP requests for retrieving an EV owner by NIC.
 * Author:   Dulanga Wimalagunasekara
 * Date:     04-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.GetByNIC;
using Application.EVOwners.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

// Maps the endpoint for retrieving data by NIC within the application.

internal sealed class GetByNic : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("evowners/nic/{nic}", async (
            string nic,
            IQueryHandler<GetEvOwnerByNicQuery, EVOwnerResponse> handler) =>
        {
            var query = new GetEvOwnerByNicQuery(nic);
            
            Result<EVOwnerResponse> result = await handler.Handle(query, CancellationToken.None);
            
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("GetEVOwnerByNIC")
        .WithSummary("Get EV owner by NIC (alternative route)")
        .WithDescription("Retrieves a specific EV owner by their National Identity Card (NIC) number using alternative URL pattern")
        .Produces<EVOwnerResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.EVOwnersRead);
    }
}
