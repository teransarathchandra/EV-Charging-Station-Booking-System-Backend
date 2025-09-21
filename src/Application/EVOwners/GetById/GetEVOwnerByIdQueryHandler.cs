using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SharedKernel;

namespace Application.EVOwners.GetById;

internal sealed class GetEVOwnerByIdQueryHandler(IApplicationDbContext context) 
    : IQueryHandler<GetEVOwnerByIdQuery, EVOwnerResponse>
{
    public async Task<Result<EVOwnerResponse>> Handle(GetEVOwnerByIdQuery query, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == query.Id, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure<EVOwnerResponse>(EVOwnerErrors.NotFound(query.Id));
        }

        var response = new EVOwnerResponse
        {
            Id = evOwner.Id,
            NIC = evOwner.NIC,
            FirstName = evOwner.FirstName,
            LastName = evOwner.LastName,
            Email = evOwner.Email,
            PhoneNumber = evOwner.PhoneNumber,
            IsActive = evOwner.IsActive,
            CreatedDate = evOwner.CreatedDate,
            DeactivatedDate = evOwner.DeactivatedDate,
            DeactivatedBy = evOwner.DeactivatedBy
        };

        return Result.Success(response);
    }
}