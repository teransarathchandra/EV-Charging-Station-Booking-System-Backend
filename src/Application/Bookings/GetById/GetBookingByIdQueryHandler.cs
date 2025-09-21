using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.GetById;

internal sealed class GetBookingByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetBookingByIdQuery, Booking>
{
    public async Task<Result<Booking>> Handle(GetBookingByIdQuery query, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == query.Id, cancellationToken);

        if (booking is null)
        {
            return Result.Failure<Booking>(
                Error.NotFound("Booking.NotFound", "Booking not found"));
        }

        return booking;
    }
}