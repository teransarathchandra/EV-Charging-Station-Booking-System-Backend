using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.UpdateProfile;

internal sealed class UpdateProfileCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateProfileCommand>
{
    public async Task<Result> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .SingleOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure(EVOwnerErrors.NotFoundByNIC(command.NIC));
        }

        if (!string.IsNullOrWhiteSpace(command.Email) && command.Email != evOwner.Email)
        {
            EVOwner? existingEVOwnerByEmail = await context.EVOwners
                .SingleOrDefaultAsync(e => e.Email == command.Email && e.NIC != command.NIC, cancellationToken);

            if (existingEVOwnerByEmail is not null)
            {
                return Result.Failure(EVOwnerErrors.EmailNotUnique);
            }

            evOwner.Email = command.Email;
        }

        if (!string.IsNullOrWhiteSpace(command.FirstName))
        {
            evOwner.FirstName = command.FirstName!.Trim();
        }

        if (!string.IsNullOrWhiteSpace(command.LastName))
        {
            evOwner.LastName = command.LastName!.Trim();
        }

        if (!string.IsNullOrWhiteSpace(command.Phone))
        {
            evOwner.PhoneNumber = command.Phone;
        }

        evOwner.Raise(new EVOwnerUpdatedDomainEvent(evOwner.NIC));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
