/*
 * -----------------------------------------------------------
 * File:     RegisterUserCommandHandler.cs
 * Purpose:  Handles commands for registering new users.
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

namespace Application.Users.Register;

// Handles user registration commands by interacting with the database context and password hasher

internal sealed class RegisterUserCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    : ICommandHandler<RegisterUserCommand, ObjectId>
{
    // Handles user registration by processing the command asynchronously and returning the result with an ObjectId.
    public async Task<Result<ObjectId>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        // Checks if a user with the specified email already exists in the database asynchronously
        if (await context.Users.AnyAsync(u => u.Email == command.Email, cancellationToken))
        {
            return Result.Failure<ObjectId>(UserErrors.EmailNotUnique);
        // Asynchronously retrieves a single UserRole with the specified condition without tracking changes
        }

        Domain.UserRoles.UserRole? backofficeRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Name == Domain.UserRoles.UserRole.RoleNames.Backoffice, cancellationToken);

        // Checks if the backofficeRole object is null before proceeding

        if (backofficeRole is null)
        {
            return Result.Failure<ObjectId>(UserErrors.RoleNotFound);
        }

        var user = new User(command.FirstName, command.LastName, command.Email, backofficeRole.Id, passwordHasher.Hash(command.Password));

        user.Raise(new UserRegisteredDomainEvent(user.Id));

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
