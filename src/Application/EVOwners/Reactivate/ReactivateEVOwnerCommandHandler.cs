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
            .SingleOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.NIC));
        }

        if (evOwner.IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyActive);
        }

        evOwner.IsActive = true;
        evOwner.DeactivatedDate = null;
        evOwner.DeactivatedBy = null;

        evOwner.Raise(new EVOwnerReactivatedDomainEvent(evOwner.NIC, command.ReactivatedByUserId));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}