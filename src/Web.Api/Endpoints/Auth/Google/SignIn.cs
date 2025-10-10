/*
 * -----------------------------------------------------------
 * File:     SignIn.cs
 * Purpose:  Handles HTTP requests for Google OAuth authentication.
 * Author:   Prashan Samarathunge
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Auth.SignInWithGoogle;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Auth.Google;

internal sealed class SignIn : IEndpoint
{
    public sealed record Request(string IdToken);

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/google/sign-in", async (
            Request request,
            ICommandHandler<SignInWithGoogleCommand, AuthTokenResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new SignInWithGoogleCommand(request.IdToken);

            Result<AuthTokenResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Authentication)
        .WithName("SignInWithGoogle")
        .WithSummary("Sign in with Google OAuth")
        .WithDescription("Authenticates users (both EVOwners and Admin Users) using Google OAuth ID token and returns JWT access token")
        .Produces<AuthTokenResponse>()
        .Produces<Error>(400)
        .Produces(401);
    }
}
