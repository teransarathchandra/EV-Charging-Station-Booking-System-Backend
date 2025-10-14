using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.EVOwners.GetMyBookings;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class GetMyBookings : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("evowners/bookings", async (
                IUserContext userContext,
                IQueryHandler<GetMyBookingsQuery, IReadOnlyList<MyBookingResponse>> handler,
                CancellationToken cancellationToken) =>
            {
                string nic = userContext.UserIdentifier;

                var query = new GetMyBookingsQuery(nic);

                Result<IReadOnlyList<MyBookingResponse>> result = await handler.Handle(query, cancellationToken);

                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.CurrentEVOwner)
            .WithName("GetMyBookings")
            .WithSummary("Get current EV owner's bookings")
            .WithDescription("Retrieves all bookings for the authenticated EV owner")
            .Produces<IReadOnlyList<MyBookingResponse>>()
            .Produces(401)
            .Produces<Error>(404)
            .RequireAuthorization();
    }
}
