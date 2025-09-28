using Application.Abstractions.Messaging;
using Application.Bookings.GetByEVOwner;
using Domain.Bookings;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Bookings;

internal sealed class GetByEVOwner : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("bookings/evowner/{evOwnerNIC}", async (
            string evOwnerNIC,
            IQueryHandler<GetBookingsByEVOwnerQuery, IReadOnlyList<Booking>> handler,
            CancellationToken cancellationToken) =>
        {
            GetBookingsByEVOwnerQuery query = new(evOwnerNIC);

            Result<IReadOnlyList<Booking>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Bookings)
        .HasPermission(Permissions.BookingsRead);
    }
}