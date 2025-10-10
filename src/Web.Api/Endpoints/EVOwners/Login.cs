/*
 * -----------------------------------------------------------
 * File:     Login.cs
 * Purpose:  Handles HTTP requests for EV owner authentication and login.
 * Author:   Dulanga Wimalagunasekara
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.Login;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class Login : IEndpoint
{
    public sealed record Request(string Email, string Password);

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("evowners/login", async (
            Request request,
            ICommandHandler<LoginEVOwnerCommand, LoginEVOwnerResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new LoginEVOwnerCommand(
                request.Email,
                request.Password);

            Result<LoginEVOwnerResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("LoginEVOwner")
        .WithSummary("Authenticate EV owner")
        .WithDescription("Authenticates an EV owner with email and password, returns JWT access token")
        .Produces<LoginEVOwnerResponse>()
        .Produces<Error>(400)
        .Produces(401);
    }
}
