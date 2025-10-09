using Application.Abstractions.Messaging;
using Application.Maps.GetPlaces;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;


namespace Web.Api.Endpoints.Maps;

internal sealed class GetPlaces : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("maps/places", async (
                string input,
                IQueryHandler<GetPlacesQuery, string> handler,
                CancellationToken cancellationToken) =>
            {
                var query = new GetPlacesQuery(input);
                Result<string> result = await handler.Handle(query, cancellationToken);
                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.Maps)
            .WithName("GetPlaces")
            .WithSummary("Get address predictions from Google Places API")
            .Produces<string>()
            .Produces<Error>(400)
            .Produces(401)
            .Produces(403);
    }
}
