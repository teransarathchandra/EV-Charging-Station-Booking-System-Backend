using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.SelfDeactivate;

internal sealed class SelfDeactivateEVOwnerCommandHandler(IApplicationDbContext context) 
    : ICommandHandler<SelfDeactivateEVOwnerCommand>
{
    public async Task<Result> Handle(SelfDeactivateEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.NIC));
        }

        if (!evOwner.IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyDeactivated);
        }

        Result deactivationResult = evOwner.SelfDeactivate();
        
        if (deactivationResult.IsFailure)
        {
            return deactivationResult;
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
