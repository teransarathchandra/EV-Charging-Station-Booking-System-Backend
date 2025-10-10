/*
 * -----------------------------------------------------------
 * File:     DeactivateEVOwnerCommandHandler.cs
 * Purpose:  Handles commands for deactivating EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Deactivate;

internal sealed class DeactivateEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<DeactivateEVOwnerCommand>
{
    public async Task<Result> Handle(DeactivateEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.NIC));
        }

        if (!evOwner.IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyDeactivated);
        }

        evOwner.Deactivate(command.DeactivatedByUserId);

        evOwner.Raise(new EVOwnerDeactivatedDomainEvent(evOwner.NIC, command.DeactivatedByUserId));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
