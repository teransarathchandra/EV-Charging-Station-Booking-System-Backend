using Application.Abstractions.Messaging;
using Application.EVOwners.GetAll;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("evowners", async (
            IQueryHandler<GetAllEVOwnersQuery, PaginatedEVOwnerResponse> handler,
            CancellationToken cancellationToken,
            int page = 1,
            int limit = 10,
            string? search = null,
            string? status = null,
            string? sortBy = null,
            string? sortOrder = "asc") =>
        {
            GetAllEVOwnersQuery query = new(page, limit, search, status, sortBy, sortOrder);

            Result<PaginatedEVOwnerResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .HasPermission(Permissions.EVOwnersRead);
    }
}