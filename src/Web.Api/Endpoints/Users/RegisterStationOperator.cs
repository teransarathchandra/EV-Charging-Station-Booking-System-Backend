/*
 * -----------------------------------------------------------
 * File:     RegisterStationOperator.cs
 * Purpose:  Handles HTTP requests for station operator registration.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Users.RegisterStationOperator;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

internal sealed class RegisterStationOperator : IEndpoint
{
    public sealed record Request(string Email, string FirstName, string LastName, string Password);

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/station-operators/register", async (
                Request request,
                ICommandHandler<RegisterStationOperatorCommand, ObjectId> handler,
                CancellationToken cancellationToken) =>
            {
                var command = new RegisterStationOperatorCommand(
                    request.Email,
                    request.FirstName,
                    request.LastName,
                    request.Password);

                Result<ObjectId> result = await handler.Handle(command, cancellationToken);

                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.Users)
            .WithName("RegisterStationOperator")
            .WithSummary("Register a new station operator")
            .WithDescription("Creates a new station operator account that requires approval by backoffice before activation")
            .Produces<ObjectId>()
            .Produces<Error>(400)
            .Produces<Error>(409)
            .AllowAnonymous();
    }
}
