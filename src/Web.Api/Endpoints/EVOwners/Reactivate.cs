/*
 * -----------------------------------------------------------
 * File:     Reactivate.cs
 * Purpose:  Handles HTTP requests for reactivating EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.Reactivate;
using MongoDB.Bson;
using SharedKernel;
using System.Security.Claims;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

// Maps the Reactivate endpoint to the application's route builder

internal sealed class Reactivate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("evowners/{nic}/reactivate", async (
            string nic,
            ClaimsPrincipal user,
            ICommandHandler<ReactivateEVOwnerCommand> handler) =>
        {
            string? userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // Checks if userIdClaim is null, empty, or not a valid ObjectId before proceeding
            if (string.IsNullOrEmpty(userIdClaim) || !ObjectId.TryParse(userIdClaim, out ObjectId userId))
            {
                return Results.Unauthorized();
            }

            var command = new ReactivateEVOwnerCommand(nic, userId);

            Result result = await handler.Handle(command, CancellationToken.None);

            // Returns the result of the match operation, executing the first function if the match is successful

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("ReactivateEVOwner")
        .WithSummary("Reactivate EV owner account")
        .WithDescription("Reactivates a previously deactivated EV owner account, restoring full access to login and booking features")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.EVOwnersManage);
    }
}
