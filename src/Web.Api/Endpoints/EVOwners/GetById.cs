using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("evowners/{nic}", async (
            string nic,
            IQueryHandler<GetEVOwnerByIdQuery, EVOwnerResponse> handler) =>
        {
            var query = new GetEVOwnerByIdQuery(nic);
            
            Result<EVOwnerResponse> result = await handler.Handle(query, CancellationToken.None);
            
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersAccess);
    }
}