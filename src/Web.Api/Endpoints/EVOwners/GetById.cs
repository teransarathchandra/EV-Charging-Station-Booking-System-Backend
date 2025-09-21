using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/evowners/{id}", async (
            string id,
            IQueryHandler<GetEVOwnerByIdQuery, EVOwnerResponse> handler) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            var query = new GetEVOwnerByIdQuery(objectId);
            
            Result<EVOwnerResponse> result = await handler.Handle(query, CancellationToken.None);
            
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersAccess);
    }
}