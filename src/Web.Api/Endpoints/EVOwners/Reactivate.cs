using Application.Abstractions.Messaging;
using Application.EVOwners.Reactivate;
using MongoDB.Bson;
using SharedKernel;
using System.Security.Claims;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class Reactivate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/evowners/{id}/reactivate", async (
            string id,
            ClaimsPrincipal user,
            ICommandHandler<ReactivateEVOwnerCommand> handler) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            string? userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !ObjectId.TryParse(userIdClaim, out ObjectId userId))
            {
                return Results.Unauthorized();
            }

            var command = new ReactivateEVOwnerCommand(objectId, userId);

            Result result = await handler.Handle(command, CancellationToken.None);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersManage);
    }
}