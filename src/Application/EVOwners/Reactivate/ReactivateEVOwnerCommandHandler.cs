/*
 * -----------------------------------------------------------
 * File:     ReactivateEVOwnerCommandHandler.cs
 * Purpose:  Handles commands for reactivating EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Reactivate;

// Handles the command to reactivate an EV owner by interacting with the application database context

internal sealed class ReactivateEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<ReactivateEVOwnerCommand>
{
    // Handles the reactivation process for an EVOwner based on the provided command asynchronously
    public async Task<Result> Handle(ReactivateEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);

        // Checks if the event owner object is null before proceeding

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.NIC));
        // Checks if the event owner is currently active
        }

        if (evOwner.IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyActive);
        }

        evOwner.IsActive = true;
        evOwner.DeactivatedDate = null;
        evOwner.DeactivatedBy = null;

        evOwner.Raise(new EVOwnerReactivatedDomainEvent(evOwner.NIC, command.ReactivatedByUserId));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
