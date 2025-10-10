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

internal sealed class DeactivateUserCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeactivateUserCommand, bool>
{
    public async Task<Result<bool>> Handle(DeactivateUserCommand command, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(command.UserId, out ObjectId userId))
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        }

        User? user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.Failure<bool>(UserErrors.NotFoundById);
        }

        user.Deactivate();

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
