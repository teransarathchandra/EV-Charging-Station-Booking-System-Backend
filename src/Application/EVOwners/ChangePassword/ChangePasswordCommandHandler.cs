using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Authentication;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.ChangePassword;

internal sealed class ChangePasswordCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher)
    : ICommandHandler<ChangePasswordCommand>
{
    public async Task<Result> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.NIC));
        }

        bool verified = passwordHasher.Verify(command.CurrentPassword, evOwner.PasswordHash);

        if (!verified)
        {
            return Result.Failure(EVOwnerErrors.InvalidPassword);
        }

        evOwner.PasswordHash = passwordHasher.Hash(command.NewPassword);

        evOwner.Raise(new EVOwnerUpdatedDomainEvent(evOwner.NIC));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

