using Application.Abstractions.Messaging;
using Application.EVOwners.Delete;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class Delete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("api/v1/evowners/{id}", async (
            string id,
            ICommandHandler<DeleteEVOwnerCommand> handler) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            var command = new DeleteEVOwnerCommand(objectId);

            Result result = await handler.Handle(command, CancellationToken.None);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersManage);
    }
}