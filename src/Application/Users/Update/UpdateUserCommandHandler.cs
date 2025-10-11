/*
 * -----------------------------------------------------------
 * File:     UpdateUserCommandHandler.cs
 * Purpose:  Handles commands for updating user information.
 * Author:   Prashan Samarathunge
 * Date:     07-OCT-2025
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

namespace Application.Users.Update;

// Handles the update user command by processing the provided data and interacting with the database context.

internal sealed class UpdateUserCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher)
    : ICommandHandler<UpdateUserCommand, bool>
{
    public async Task<Result<bool>> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        // Attempts to parse the UserId string into an ObjectId and checks for success
        if (!ObjectId.TryParse(command.UserId, out ObjectId userId))
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        // Attempts to parse the RoleId string into an ObjectId and checks for success
        }

        if (!ObjectId.TryParse(command.RoleId, out ObjectId roleId))
        {
            return Result.Failure<bool>(UserErrors.RoleNotFound);
        }

        User? user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        // Checks if the user object is null before proceeding

        if (user is null)
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        }

        // Check if email is unique (exclude current user)
        bool emailExists = await context.Users
            .AnyAsync(u => u.Email == command.Email && u.Id != userId, cancellationToken);

        // Checks if the email already exists in the system

        if (emailExists)
        {
            return Result.Failure<bool>(UserErrors.EmailNotUnique);
        }

        // Check if role exists
        bool roleExists = await context.UserRoles
            .AnyAsync(r => r.Id == roleId, cancellationToken);

        // Checks if the specified role does not already exist

        if (!roleExists)
        {
            return Result.Failure<bool>(UserErrors.RoleNotFound);
        }

        // Update user properties
        user.Email = command.Email;
        user.FirstName = command.FirstName;
        user.LastName = command.LastName;
        user.UserRoleId = roleId;

        // Checks if a new password is provided to update the current password

        // Update password if provided
        if (!string.IsNullOrWhiteSpace(command.Password))
        {
            user.PasswordHash = passwordHasher.Hash(command.Password);
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
