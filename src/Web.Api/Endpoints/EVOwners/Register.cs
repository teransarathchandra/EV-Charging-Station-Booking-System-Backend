/*
 * -----------------------------------------------------------
 * File:     Register.cs
 * Purpose:  Handles HTTP requests for EV owner registration.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.Register;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class Register : IEndpoint
{
    public sealed record Request(
        string NIC,
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber,
        string Password);

    // Sets up and maps API endpoints using the provided route builder

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("evowners/register", async (
            Request request,
            ICommandHandler<RegisterEVOwnerCommand, string> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new RegisterEVOwnerCommand(
                request.NIC,
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.Password);

            Result<string> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .WithName("RegisterEVOwner")
        .WithSummary("Register a new EV owner")
        .WithDescription("Creates a new EV owner account with NIC validation and password hashing")
        .Produces<string>()
        .Produces<Error>(400)
        .Produces<Error>(409);
    }
}
