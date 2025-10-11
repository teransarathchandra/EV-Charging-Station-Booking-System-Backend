/*
 * -----------------------------------------------------------
 * File:     Update.cs
 * Purpose:  Handles HTTP requests for updating user information.
 * Author:   Prashan Samarathunge
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Users.Update;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

internal sealed class Update : IEndpoint
{
    public sealed record Request(
        string Email,
        string FirstName,
        string LastName,
        string RoleId,
        string? Password = null
    );

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/{id}", async (
            string id, 
            Request request, 
            ICommandHandler<UpdateUserCommand, bool> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateUserCommand(
                id,
                request.Email,
                request.FirstName,
                request.LastName,
                request.RoleId,
                request.Password
            );

            Result<bool> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Users)
        .WithName("UpdateUser")
        .WithSummary("Update an existing user")
        .WithDescription("Updates user information including email, name, role, and optionally password")
        .Produces<bool>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .Produces<Error>(409);
    }
}
