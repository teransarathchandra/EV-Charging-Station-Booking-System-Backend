/*
 * -----------------------------------------------------------
 * File:     LoginEVOwnerCommandHandler.cs
 * Purpose:  Handles commands for EV owner authentication and login.
 * Author:   Dulanga Wimalagunasekara
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.Login;

internal sealed class LoginEVOwnerCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider) : ICommandHandler<LoginEVOwnerCommand, string>
{
    public async Task<Result<string>> Handle(LoginEVOwnerCommand command, CancellationToken cancellationToken)
    {
        EVOwner? evOwner = await context.EVOwners
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Email == command.Email, cancellationToken);

        if (evOwner is null)
        {
            return Result.Failure<string>(EVOwnerErrors.NotFoundByEmail);
        }

        if (!evOwner.IsActive)
        {
            return Result.Failure<string>(EVOwnerErrors.AccountDeactivated);
        }

        bool verified = passwordHasher.Verify(command.Password, evOwner.PasswordHash);

        if (!verified)
        {
            return Result.Failure<string>(EVOwnerErrors.NotFoundByEmail);
        }

        string token = tokenProvider.Create(evOwner);

        return token;
    }
}
