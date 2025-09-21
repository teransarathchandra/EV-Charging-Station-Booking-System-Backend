using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Deactivate;

internal sealed class DeactivateEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<DeactivateEVOwnerCommand>
{
    public async Task<Result> Handle(DeactivateEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.Id == command.Id, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFound(command.Id));
        }

        if (!evOwner.IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyDeactivated);
        }

        evOwner.Deactivate(command.DeactivatedByUserId);

        evOwner.Raise(new EVOwnerDeactivatedDomainEvent(evOwner.Id, command.DeactivatedByUserId));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}