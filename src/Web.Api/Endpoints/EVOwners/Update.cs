using Application.Abstractions.Messaging;
using Application.EVOwners.Update;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class Update : IEndpoint
{
    public sealed record Request(
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/v1/evowners/{id}", async (
            string id,
            Request request,
            ICommandHandler<UpdateEVOwnerCommand> handler) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            var command = new UpdateEVOwnerCommand(
                objectId,
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber);

            Result result = await handler.Handle(command, CancellationToken.None);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersManage);
    }
}