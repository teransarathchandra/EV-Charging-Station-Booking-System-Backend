/*
 * -----------------------------------------------------------
 * File:     GetUserByIdQueryHandler.cs
 * Purpose:  Handles queries for retrieving a user by ID.
 * Author:   Prashan Samarathunge
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.GetById;

// Handles queries to retrieve a user by ID using the application's database context and user context.

internal sealed class GetUserByIdQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    // Handles the query to retrieve a user by ID asynchronously and returns the result.
    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        // Checks if the query's UserId does not match the current user's UserId to enforce user-specific access control
        if (query.UserId != userContext.UserId)
        {
            return Result.Failure<UserResponse>(UserErrors.Unauthorized());
        // Retrieves the user with the specified UserId along with their associated role from the database
        }

        UserResponse? user = await context.Users
            .Where(u => u.Id == query.UserId)
            .Join(context.UserRoles,
                u => u.UserRoleId,
                ur => ur.Id,
                (u, ur) => new UserResponse
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    RoleName = ur.Name
                })
            .SingleOrDefaultAsync(cancellationToken);

        // Checks if the user object is null before proceeding

        if (user is null)
        {
            return Result.Failure<UserResponse>(UserErrors.NotFoundById);
        }

        return user;
    }
}
