/*
 * -----------------------------------------------------------
 * File:     Deactivate.cs
 * Purpose:  Handles HTTP requests for deactivating EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.Deactivate;
using MongoDB.Bson;
using SharedKernel;
using System.Security.Claims;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

// Maps the deactivate endpoint to the application's route builder

internal sealed class Deactivate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("evowners/{nic}/deactivate", async (
            string nic,
            ClaimsPrincipal user,
            ICommandHandler<DeactivateEVOwnerCommand> handler) =>
        {
            string? userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // Checks if userIdClaim is null, empty, or not a valid ObjectId before proceeding
            if (string.IsNullOrEmpty(userIdClaim) || !ObjectId.TryParse(userIdClaim, out ObjectId userId))
            {
                return Results.Unauthorized();
            }

            var command = new DeactivateEVOwnerCommand(nic, userId);

            Result result = await handler.Handle(command, CancellationToken.None);

            // Returns the value when the result is a success case using pattern matching

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("DeactivateEVOwner")
        .WithSummary("Deactivate EV owner account")
        .WithDescription("Deactivates an EV owner account, preventing login and booking access until reactivated")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.EVOwnersManage);
    }
}
