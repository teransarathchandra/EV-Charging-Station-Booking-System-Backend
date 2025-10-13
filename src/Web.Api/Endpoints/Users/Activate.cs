/*
 * -----------------------------------------------------------
 * File:     Activate.cs
 * Purpose:  Handles HTTP requests for activating user accounts.
 * Author:   Prashan Samarathunge
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Users.Activate;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

// Maps the activation endpoint to the application's route builder

internal sealed class Activate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/{id}/activate", async (
            string id, 
            ICommandHandler<ActivateUserCommand, bool> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new ActivateUserCommand(id);

            Result<bool> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Users)
        .WithName("ActivateUser")
        .WithSummary("Activate a user account")
        .WithDescription("Activates a user account by setting IsActive to true")
        .Produces<bool>()
        .Produces<Error>(400)
        .Produces(404)
        .HasPermission(Permissions.UsersActivate);
    }
}
