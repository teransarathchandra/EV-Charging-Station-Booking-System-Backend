/*
 * -----------------------------------------------------------
 * File:     GetAll.cs
 * Purpose:  Handles HTTP requests for retrieving all user roles.
 * Author:   Prashan Samarathunge
 * Date:     26-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.UserRoles.GetAll;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.UserRoles;

// Maps the endpoint to retrieve all items or data.

internal sealed class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("user-roles", async (
            IQueryHandler<GetAllUserRolesQuery, IReadOnlyList<UserRoleResponse>> handler,
            CancellationToken cancellationToken = default) =>
        {
            var query = new GetAllUserRolesQuery();
            
            Result<IReadOnlyList<UserRoleResponse>> result = await handler.Handle(query, cancellationToken);
            
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.UserRoles)
        .WithName("GetAllUserRoles")
        .WithSummary("Get all active user roles")
        .WithDescription("Retrieves a list of all active user roles in the system.");
    }
}
