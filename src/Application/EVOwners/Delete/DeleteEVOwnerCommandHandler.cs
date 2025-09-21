using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Delete;

internal sealed class DeleteEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<DeleteEVOwnerCommand>
{
    public async Task<Result> Handle(DeleteEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.Id == command.Id, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFound(command.Id));
        }

        bool hasActiveBookings = await context.Bookings
            .AnyAsync(b => b.EVOwnerId == command.Id && 
                          (b.Status == Domain.Bookings.BookingStatus.Pending || 
                           b.Status == Domain.Bookings.BookingStatus.Approved ||
                           b.Status == Domain.Bookings.BookingStatus.InProgress), 
                      cancellationToken);

        if (hasActiveBookings)
        {
            return Result.Failure(EVOwnerErrors.CannotDeleteWithActiveBookings);
        }

        evOwner.Raise(new EVOwnerDeletedDomainEvent(evOwner.Id));

        context.EVOwners.Remove(evOwner);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}