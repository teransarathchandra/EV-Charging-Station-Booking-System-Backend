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

// Handles queries to retrieve all user roles from the database.

internal sealed class GetAllUserRolesQueryHandler(IApplicationDbContext context) : IQueryHandler<GetAllUserRolesQuery, IReadOnlyList<UserRoleResponse>>
{
    // Handles the query to retrieve all user roles asynchronously and returns the result.
    public async Task<Result<IReadOnlyList<UserRoleResponse>>> Handle(GetAllUserRolesQuery request, CancellationToken cancellationToken)
    {
        // Asynchronously retrieves a list of user roles from the database without tracking changes
        List<UserRoleResponse> userRoles = await context.UserRoles
            .AsNoTracking()
            .Where(ur => ur.IsActive)
            .OrderBy(ur => ur.Name)
            .ProjectToType<UserRoleResponse>()
            .ToListAsync(cancellationToken);

        return userRoles;
    }
}
