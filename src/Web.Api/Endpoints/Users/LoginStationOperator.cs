/*
 * -----------------------------------------------------------
 * File:     LoginStationOperator.cs
 * Purpose:  Handles HTTP requests for station operator login.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Users.LoginStationOperator;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

internal sealed class LoginStationOperator : IEndpoint
{
    public sealed record Request(string Email, string Password);

    public sealed record Response(string Token);

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/station-operators/login", async (
                Request request,
                ICommandHandler<LoginStationOperatorCommand, string> handler,
                CancellationToken cancellationToken) =>
            {
                var command = new LoginStationOperatorCommand(request.Email, request.Password);

                Result<string> result = await handler.Handle(command, cancellationToken);

                return result.Match(token => Results.Ok(new Response(token)), CustomResults.Problem);
            })
            .WithTags(Tags.Users)
            .WithName("LoginStationOperator")
            .WithSummary("Login station operator")
            .WithDescription("Authenticates a station operator and returns a JWT token. Account must be approved by backoffice.")
            .Produces<Response>()
            .Produces<Error>(400)
            .Produces<Error>(401)
            .Produces<Error>(403)
            .AllowAnonymous();
    }
}
