/*
 * -----------------------------------------------------------
 * File:     Deactivate.cs
 * Purpose:  Handles HTTP requests for deactivating user accounts.
 * Author:   Prashan Samarathunge
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Users.Deactivate;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

// Maps the deactivation endpoint to the application's route builder

internal sealed class Deactivate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/{id}/deactivate", async (
            string id, 
            ICommandHandler<DeactivateUserCommand, bool> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new DeactivateUserCommand(id);

            Result<bool> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Users)
        .WithName("DeactivateUser")
        .WithSummary("Deactivate a user account")
        .WithDescription("Deactivates a user account by setting IsActive to false")
        .Produces<bool>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404);
    }
}
