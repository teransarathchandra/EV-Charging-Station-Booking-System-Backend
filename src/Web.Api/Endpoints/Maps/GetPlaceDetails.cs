using Application.Abstractions.Messaging;
using Application.Maps.GetPlaceDetails;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Maps;

internal sealed class GetPlaceDetails : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("maps/places/{placeId}", async (
                string placeId,
                IQueryHandler<GetPlaceDetailsQuery, string> handler,
                CancellationToken cancellationToken) =>
            {
                var query = new GetPlaceDetailsQuery(placeId);
                Result<string> result = await handler.Handle(query, cancellationToken);
                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.Maps)
            .WithName("GetPlaceDetails")
            .WithSummary("Get place details from Google Places API")
            .Produces<string>()
            .Produces<Error>(400)
            .Produces(401)
            .Produces(403);
    }
}
