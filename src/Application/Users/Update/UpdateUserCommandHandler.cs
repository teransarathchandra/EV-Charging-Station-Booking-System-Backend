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

internal sealed class UpdateUserCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher)
    : ICommandHandler<UpdateUserCommand, bool>
{
    public async Task<Result<bool>> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(command.UserId, out ObjectId userId))
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        }

        if (!ObjectId.TryParse(command.RoleId, out ObjectId roleId))
        {
            return Result.Failure<bool>(UserErrors.RoleNotFound);
        }

        User? user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        }

        // Check if email is unique (exclude current user)
        bool emailExists = await context.Users
            .AnyAsync(u => u.Email == command.Email && u.Id != userId, cancellationToken);

        if (emailExists)
        {
            return Result.Failure<bool>(UserErrors.EmailNotUnique);
        }

        // Check if role exists
        bool roleExists = await context.UserRoles
            .AnyAsync(r => r.Id == roleId, cancellationToken);

        if (!roleExists)
        {
            return Result.Failure<bool>(UserErrors.RoleNotFound);
        }

        // Update user properties
        user.Email = command.Email;
        user.FirstName = command.FirstName;
        user.LastName = command.LastName;
        user.UserRoleId = roleId;

        // Update password if provided
        if (!string.IsNullOrWhiteSpace(command.Password))
        {
            user.PasswordHash = passwordHasher.Hash(command.Password);
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
