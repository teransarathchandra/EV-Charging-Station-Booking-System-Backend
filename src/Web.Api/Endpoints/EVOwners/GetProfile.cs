using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.EVOwners.GetProfile;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class GetProfile : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("evowners/profile", async (
            IUserContext userContext,
            IQueryHandler<GetProfileQuery, ProfileResponse> handler,
            CancellationToken cancellationToken) =>
        {
            string nic = userContext.UserIdentifier;

            GetProfileQuery query = new(nic);

            Result<ProfileResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.CurrentEVOwner)
        .WithName("GetProfile")
        .WithSummary("Get current ev owner profile")
        .WithDescription("Retrieves the authenticated EV owner's profile information")
        .Produces<ProfileResponse>()
        .Produces(401)
        .Produces<Error>(404)
        .RequireAuthorization();
    }
}
