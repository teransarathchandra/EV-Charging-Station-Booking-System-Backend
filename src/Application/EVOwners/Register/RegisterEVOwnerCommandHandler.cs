using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.EVOwners.Register;

internal sealed class RegisterEVOwnerCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    : ICommandHandler<RegisterEVOwnerCommand, ObjectId>
{
    public async Task<Result<ObjectId>> Handle(RegisterEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? existingEVOwnerByNIC = await context.EVOwners
            .FirstOrDefaultAsync(e => e.NIC == command.NIC, cancellationToken);
        
        if (existingEVOwnerByNIC is not null)
        {
            return Result.Failure<ObjectId>(EVOwnerErrors.NICNotUnique);
        }

        EVOwner? existingEVOwnerByEmail = await context.EVOwners
            .FirstOrDefaultAsync(e => e.Email == command.Email, cancellationToken);
        
        if (existingEVOwnerByEmail is not null)
        {
            return Result.Failure<ObjectId>(EVOwnerErrors.EmailNotUnique);
        }

        Domain.UserRoles.UserRole? evUserRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Name == Domain.UserRoles.UserRole.RoleNames.EVUser, cancellationToken);

        if (evUserRole is null)
        {
            return Result.Failure<ObjectId>(EVOwnerErrors.RoleNotFound);
        }

        var evOwner = new EVOwner(
            command.NIC,
            command.FirstName,
            command.LastName,
            command.Email,
            command.PhoneNumber,
            passwordHasher.Hash(command.Password),
            evUserRole.Id);

        evOwner.Raise(new EVOwnerRegisteredDomainEvent(evOwner.Id));

        context.EVOwners.Add(evOwner);

        await context.SaveChangesAsync(cancellationToken);

        return evOwner.Id;
    }
}