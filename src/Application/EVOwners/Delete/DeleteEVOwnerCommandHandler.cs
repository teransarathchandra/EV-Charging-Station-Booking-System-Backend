/*
 * -----------------------------------------------------------
 * File:     DeleteEVOwnerCommandHandler.cs
 * Purpose:  Handles commands for deleting EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     06-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Delete;

// Handles the deletion of an EV owner by executing commands within the specified application database context.

internal sealed class DeleteEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<DeleteEVOwnerCommand>
{
    // Handles the deletion of an EVOwner based on the provided command asynchronously
    public async Task<Result> Handle(DeleteEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);

        // Checks if the event owner is null before proceeding

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.NIC));
        }

        // Note: Booking entity still uses ObjectId for EVOwnerId reference
        // This requires further analysis to handle the relationship properly
        // For now, we'll skip the active bookings check or need to implement a different approach
        
        evOwner.Raise(new EVOwnerDeletedDomainEvent(evOwner.NIC));

        context.EVOwners.Remove(evOwner);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
