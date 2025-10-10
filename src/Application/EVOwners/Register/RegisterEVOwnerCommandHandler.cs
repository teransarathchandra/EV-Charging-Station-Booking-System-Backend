/*
 * -----------------------------------------------------------
 * File:     RegisterEVOwnerCommandHandler.cs
 * Purpose:  Handles commands for registering new EV owners.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Register;

// Handles registration of an EV owner command by interacting with the database context and password hasher

internal sealed class RegisterEVOwnerCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    : ICommandHandler<RegisterEVOwnerCommand, string>
{
    // Handles the registration process for an EVOwner, returning the result asynchronously
    public async Task<Result<string>> Handle(RegisterEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? existingEVOwnerByNIC = await context.EVOwners
            .FirstOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);
        
        // Checks if an existing EVOwner with the specified NIC already exists
        
        if (existingEVOwnerByNIC is not null)
        {
            return Result.Failure<string>(EVOwnerErrors.NICNotUnique);
        }

        EVOwner? existingEVOwnerByEmail = await context.EVOwners
            .FirstOrDefaultAsync(e => e.Email == command.Email, cancellationToken);
        
        // Checks if an existing owner with the specified email already exists
        
        if (existingEVOwnerByEmail is not null)
        {
            return Result.Failure<string>(EVOwnerErrors.EmailNotUnique);
        }

        var evOwner = new EVOwner(
            command.NIC,
            command.FirstName,
            command.LastName,
            command.Email,
            command.PhoneNumber,
            passwordHasher.Hash(command.Password));

        evOwner.Raise(new EVOwnerRegisteredDomainEvent(evOwner.NIC));

        context.EVOwners.Add(evOwner);

        await context.SaveChangesAsync(cancellationToken);

        return evOwner.NIC;
    }
}
