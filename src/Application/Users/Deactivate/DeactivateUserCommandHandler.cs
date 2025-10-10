/*
 * -----------------------------------------------------------
 * File:     DeactivateUserCommandHandler.cs
 * Purpose:  Handles commands for deactivating user accounts.
 * Author:   Prashan Samarathunge
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.Users.Deactivate;

// Handles the deactivation of a user by processing DeactivateUserCommand using the application's database context.

internal sealed class DeactivateUserCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeactivateUserCommand, bool>
{
    // Handles the deactivation of a user asynchronously based on the provided command.
    public async Task<Result<bool>> Handle(DeactivateUserCommand command, CancellationToken cancellationToken)
    {
        // Attempts to parse the UserId string into an ObjectId and proceeds if successful
        if (!ObjectId.TryParse(command.UserId, out ObjectId userId))
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        }

        User? user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        // Checks if the user object is null before proceeding

        if (user is null)
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        }

        user.Deactivate();

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
