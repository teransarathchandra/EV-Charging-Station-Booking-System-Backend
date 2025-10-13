/*
 * -----------------------------------------------------------
 * File:     LoginStationOperatorCommandHandler.cs
 * Purpose:  Handles commands for station operator authentication and login.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.LoginStationOperator;

// Handles station operator login by validating credentials, role, and active status before generating an authentication token

internal sealed class LoginStationOperatorCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider) : ICommandHandler<LoginStationOperatorCommand, string>
{
    public async Task<Result<string>> Handle(LoginStationOperatorCommand command, CancellationToken cancellationToken)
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

        // Check if the user is active (approved by backoffice)
        if (!user.IsActive)
        {
            return Result.Failure<string>(
                Error.Forbidden("User.NotActive", "Station operator account is not yet approved by backoffice"));
        }

        bool verified = passwordHasher.Verify(command.Password, user.PasswordHash);

        // Checks if the verification process has not been completed successfully
        if (!verified)
        {
            return Result.Failure<string>(UserErrors.NotFoundByEmail);
        }

        Domain.UserRoles.UserRole? userRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Id == user.UserRoleId, cancellationToken);

        // Checks if the userRole variable is null before proceeding
        if (userRole is null)
        {
            return Result.Failure<string>(UserErrors.RoleNotFound);
        }

        // Verify this is actually a station operator role
        if (!userRole.IsStationOperator())
        {
            return Result.Failure<string>(
                Error.Forbidden("User.InvalidRole", "User is not a station operator"));
        }

        string token = tokenProvider.Create(user, userRole.Name);

        return token;
    }
}
