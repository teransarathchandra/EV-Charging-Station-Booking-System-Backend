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
        app.MapDelete("evowners/{nic}", async (
            string nic,
            ICommandHandler<DeleteEVOwnerCommand> handler) =>
        {
            var command = new DeleteEVOwnerCommand(nic);

            Result result = await handler.Handle(command, CancellationToken.None);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersManage);
    }
}