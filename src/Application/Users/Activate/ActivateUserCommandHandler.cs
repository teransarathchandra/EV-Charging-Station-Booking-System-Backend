/*
 * -----------------------------------------------------------
 * File:     ActivateUserCommandHandler.cs
 * Purpose:  Handles commands for activating user accounts.
 * Author:   Prashan Samarathunge
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.Users.Activate;

// Handles the activation of a user by processing ActivateUserCommand using the application's database context

internal sealed class ActivateUserCommandHandler(IApplicationDbContext context)
    : ICommandHandler<ActivateUserCommand, bool>
{
    // Handles the activation of a user account asynchronously based on the provided command.
    public async Task<Result<bool>> Handle(ActivateUserCommand command, CancellationToken cancellationToken)
    {
        // Attempts to parse the UserId string into an ObjectId and handles failure.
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

        Result activateResult = user.Activate();
        // Checks if the activation result indicates a failure to handle error cases
        if (activateResult.IsFailure)
        {
            return Result.Failure<bool>(activateResult.Error);
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
