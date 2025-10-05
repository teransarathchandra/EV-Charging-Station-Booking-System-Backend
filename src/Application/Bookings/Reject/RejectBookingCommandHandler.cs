using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Bookings.Reject;

internal sealed class RejectBookingCommandHandler(IApplicationDbContext context)
    : ICommandHandler<RejectBookingCommand>
{
    public async Task<Result> Handle(RejectBookingCommand command, CancellationToken cancellationToken)
    {
        Booking? booking = await context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.BookingId, cancellationToken);

        if (booking is null)
        {
            return Result.Failure(
                Error.NotFound("Booking.NotFound", "Booking not found"));
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return Result.Failure(
                Error.Conflict("Booking.InvalidStatus", "Only pending bookings can be rejected"));
        }

        booking.Reject();

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}