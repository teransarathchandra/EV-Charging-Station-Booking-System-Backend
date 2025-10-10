/*
 * -----------------------------------------------------------
 * File:     GetAllUserRolesQueryHandler.cs
 * Purpose:  Handles queries for retrieving all user roles.
 * Author:   Prashan Samarathunge
 * Date:     26-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Mapster;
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
            .ProjectToType<UserRoleResponse>()
            .ToListAsync(cancellationToken);

        return userRoles;
    }
}
