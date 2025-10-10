/*
 * -----------------------------------------------------------
 * File:     Delete.cs
 * Purpose:  Handles HTTP requests for deleting EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     06-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.Delete;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

// Configures the DELETE endpoint routing for the application

internal sealed class Delete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("evowners/{nic}", async (
            string nic,
            ICommandHandler<DeleteEVOwnerCommand> handler) =>
        {
            var command = new DeleteEVOwnerCommand(nic);

            Result result = await handler.Handle(command, CancellationToken.None);

            // Returns the value when the result is a success case using pattern matching.

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("DeleteEVOwner")
        .WithSummary("Delete EV owner account")
        .WithDescription("Permanently deletes an EV owner account and all associated data from the system")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.EVOwnersManage);
    }
}
