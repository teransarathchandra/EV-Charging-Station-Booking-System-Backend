using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.GetByEmail;

// Handles queries to retrieve a user by email using the application database context and user context

internal sealed class GetUserByEmailQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetUserByEmailQuery, UserResponse>
{
    // Handles the query to retrieve a user by email asynchronously and returns the result.
    public async Task<Result<UserResponse>> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken)
    {
        // Asynchronously retrieves a user with a specific email and their associated user role from the database
        UserResponse? user = await context.Users
            .Where(u => u.Email == query.Email)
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
            return Result.Failure<UserResponse>(UserErrors.NotFoundByEmail);
        // Checks if the user's ID does not match the current user context's ID
        }

        if (user.Id != userContext.UserId)
        {
            return Result.Failure<UserResponse>(UserErrors.Forbidden);
        }

        return user;
    }
}
