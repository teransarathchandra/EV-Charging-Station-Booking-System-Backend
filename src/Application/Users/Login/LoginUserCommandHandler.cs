/*
 * -----------------------------------------------------------
 * File:     LoginUserCommandHandler.cs
 * Purpose:  Handles commands for user authentication and login.
 * Author:   Prashan Samarathunge
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.Login;

// Handles user login by validating credentials and generating an authentication token

internal sealed class LoginUserCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider) : ICommandHandler<LoginUserCommand, string>
{
    public async Task<Result<string>> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        // Asynchronously retrieves a single user matching the specified condition without tracking.
        User? user = await context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == command.Email, cancellationToken);

        // Checks if the user object is null before proceeding

        if (user is null)
        {
            return Result.Failure<string>(UserErrors.NotFoundByEmail);
        }

        bool verified = passwordHasher.Verify(command.Password, user.PasswordHash);

        // Checks if the verification process has not been completed successfully

        if (!verified)
        {
            return Result.Failure<string>(UserErrors.NotFoundByEmail);
        // Asynchronously retrieves a single UserRole entity matching the specified condition without tracking.
        }

        Domain.UserRoles.UserRole? userRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Id == user.UserRoleId, cancellationToken);

        // Checks if the userRole variable is null before proceeding

        if (userRole is null)
        {
            return Result.Failure<string>(UserErrors.RoleNotFound);
        }

        string token = tokenProvider.Create(user, userRole.Name);

        return token;
    }
}
