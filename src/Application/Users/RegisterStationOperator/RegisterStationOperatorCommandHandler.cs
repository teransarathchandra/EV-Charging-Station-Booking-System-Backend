/*
 * -----------------------------------------------------------
 * File:     RegisterStationOperatorCommandHandler.cs
 * Purpose:  Handles commands for registering new station operators.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.Users.RegisterStationOperator;

// Handles station operator registration commands by interacting with the database context and password hasher

internal sealed class RegisterStationOperatorCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    : ICommandHandler<RegisterStationOperatorCommand, ObjectId>
{
    // Handles station operator registration by processing the command asynchronously and returning the result with an ObjectId.
    public async Task<Result<ObjectId>> Handle(RegisterStationOperatorCommand command, CancellationToken cancellationToken)
    {
        // Checks if a user with the specified email already exists in the database asynchronously
        if (await context.Users.AnyAsync(u => u.Email == command.Email, cancellationToken))
        {
            return Result.Failure<ObjectId>(UserErrors.EmailNotUnique);
        }

        Domain.UserRoles.UserRole? stationOperatorRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Name == Domain.UserRoles.UserRole.RoleNames.StationOperator, cancellationToken);

        // Checks if the stationOperatorRole object is null before proceeding

        if (stationOperatorRole is null)
        {
            return Result.Failure<ObjectId>(UserErrors.RoleNotFound);
        }

        var user = new User(command.FirstName, command.LastName, command.Email, stationOperatorRole.Id, passwordHasher.Hash(command.Password))
        {
            IsActive = false // Station operators are inactive by default and need approval
        };

        user.Raise(new UserRegisteredDomainEvent(user.Id));

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
