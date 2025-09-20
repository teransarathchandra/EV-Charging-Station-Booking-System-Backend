using Application.Abstractions.Messaging;
using Application.EVOwners.Register;
using MongoDB.Bson;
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

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/evowners/register", async (
            Request request,
            ICommandHandler<RegisterEVOwnerCommand, ObjectId> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new RegisterEVOwnerCommand(
                request.NIC,
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.Password);

            Result<ObjectId> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners);
    }
}