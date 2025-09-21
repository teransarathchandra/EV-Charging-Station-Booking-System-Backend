using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Reactivate;

internal sealed class ReactivateEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<ReactivateEVOwnerCommand>
{
    public async Task<Result> Handle(ReactivateEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.Id == command.Id, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFound(command.Id));
        }

        if (evOwner.IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyActive);
        }

        evOwner.IsActive = true;
        evOwner.DeactivatedDate = null;
        evOwner.DeactivatedBy = null;

        evOwner.Raise(new EVOwnerReactivatedDomainEvent(evOwner.Id, command.ReactivatedByUserId));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}