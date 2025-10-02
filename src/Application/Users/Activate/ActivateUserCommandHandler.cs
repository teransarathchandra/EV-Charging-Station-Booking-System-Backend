using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.Users.Activate;

internal sealed class ActivateUserCommandHandler(IApplicationDbContext context)
    : ICommandHandler<ActivateUserCommand, bool>
{
    public async Task<Result<bool>> Handle(ActivateUserCommand command, CancellationToken cancellationToken)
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

        Result activateResult = user.Activate();
        if (activateResult.IsFailure)
        {
            return Result.Failure<bool>(activateResult.Error);
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}