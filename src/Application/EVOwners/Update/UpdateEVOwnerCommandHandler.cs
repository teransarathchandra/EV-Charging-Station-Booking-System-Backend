/*
 * -----------------------------------------------------------
 * File:     UpdateEVOwnerCommandHandler.cs
 * Purpose:  Handles commands for updating EV owner information.
 * Author:   Dulanga Wimalagunasekara
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Update;

internal sealed class UpdateEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<UpdateEVOwnerCommand>
{
    public async Task<Result> Handle(UpdateEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.CurrentNIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.CurrentNIC));
        }

        EVOwner? existingEVOwnerByEmail = await context.EVOwners
            .SingleOrDefaultAsync(e => e.Email == command.Email && e.NIC != command.CurrentNIC, cancellationToken);

        if (existingEVOwnerByEmail is not null)
        {
            return Result.Failure(EVOwnerErrors.EmailNotUnique);
        }

        EVOwner? existingEVOwnerByNIC = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.NIC && e.NIC != command.CurrentNIC, cancellationToken);

        if (existingEVOwnerByNIC is not null)
        {
            return Result.Failure(EVOwnerErrors.NICNotUnique);
        }

        evOwner.FirstName = command.FirstName;
        evOwner.LastName = command.LastName;
        evOwner.Email = command.Email;
        evOwner.PhoneNumber = command.PhoneNumber;

        evOwner.Raise(new EVOwnerUpdatedDomainEvent(evOwner.NIC));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
