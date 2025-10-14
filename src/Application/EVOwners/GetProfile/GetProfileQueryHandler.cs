using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.GetProfile;

internal sealed class GetProfileQueryHandler(IApplicationDbContext context) 
    : IQueryHandler<GetProfileQuery, ProfileResponse>
{
    public async Task<Result<ProfileResponse>> Handle(GetProfileQuery query, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.NIC == query.NIC, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure<ProfileResponse>(EVOwnerErrors.NotFoundByNIC(query.NIC));
        }

        var response = ProfileResponse.FromEVOwner(evOwner);

        return Result.Success(response);
    }
}
