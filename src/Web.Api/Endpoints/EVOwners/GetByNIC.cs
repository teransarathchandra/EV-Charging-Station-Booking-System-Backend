using Application.Abstractions.Messaging;
using Application.EVOwners.GetByNIC;
using Application.EVOwners.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class GetByNic : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/evowners/nic/{nic}", async (
            string nic,
            IQueryHandler<GetEvOwnerByNicQuery, EVOwnerResponse> handler) =>
        {
            var query = new GetEvOwnerByNicQuery(nic);
            
            Result<EVOwnerResponse> result = await handler.Handle(query, CancellationToken.None);
            
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersAccess);
    }
}