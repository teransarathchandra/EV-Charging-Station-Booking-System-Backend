using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UserRoles.GetAll;

internal sealed class GetAllUserRolesQueryHandler(IApplicationDbContext context) : IQueryHandler<GetAllUserRolesQuery, IReadOnlyList<UserRoleResponse>>
{
    public async Task<Result<IReadOnlyList<UserRoleResponse>>> Handle(GetAllUserRolesQuery request, CancellationToken cancellationToken)
    {
        List<UserRoleResponse> userRoles = await context.UserRoles
            .AsNoTracking()
            .Where(ur => ur.IsActive)
            .OrderBy(ur => ur.Name)
            .Select(ur => new UserRoleResponse
            {
                Id = ur.Id.ToString(),
                Name = ur.Name,
                Description = ur.Description,
                IsActive = ur.IsActive,
                CreatedDate = ur.CreatedDate
            })
            .ToListAsync(cancellationToken);

        return userRoles;
    }
}