using Application.Abstractions.Messaging;
using Application.Bookings.GetByEVOwner;
using Domain.Bookings;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

internal sealed class GetByEVOwner : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("bookings/evowner/{evOwnerId}", async (
            string evOwnerId,
            IQueryHandler<GetBookingsByEVOwnerQuery, IReadOnlyList<Booking>> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(evOwnerId, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid EVOwnerId format");
            }

            GetBookingsByEVOwnerQuery query = new(objectId);

            Result<IReadOnlyList<Booking>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .RequireAuthorization();
    }
}