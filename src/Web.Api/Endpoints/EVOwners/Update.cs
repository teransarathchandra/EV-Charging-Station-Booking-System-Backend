/*
 * -----------------------------------------------------------
 * File:     Update.cs
 * Purpose:  Handles HTTP requests for updating EV owner information.
 * Author:   Dulanga Wimalagunasekara
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.Update;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class Update : IEndpoint
{
    public sealed record Request(
        string NIC,
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber);

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("evowners/{nic}", async (
            string nic,
            Request request,
            ICommandHandler<UpdateEVOwnerCommand> handler) =>
        {
            var command = new UpdateEVOwnerCommand(
                nic, // Current NIC from route
                request.NIC, // New NIC from request body
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber);

            Result result = await handler.Handle(command, CancellationToken.None);

            // Returns the result of the match operation with the specified function for the success case

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("UpdateEVOwner")
        .WithSummary("Update EV owner profile")
        .WithDescription("Updates an existing EV owner's profile information including personal details and contact information")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.EVOwnersUpdate);
    }
}
