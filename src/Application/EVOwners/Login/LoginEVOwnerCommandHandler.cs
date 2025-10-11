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

// Handles login commands for EV owners by authenticating and generating tokens

internal sealed class LoginEVOwnerCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider) : ICommandHandler<LoginEVOwnerCommand, LoginEVOwnerResponse>
{
    public async Task<Result<LoginEVOwnerResponse>> Handle(LoginEVOwnerCommand command, CancellationToken cancellationToken)
    {
        // Asynchronously retrieves a single EVOwner entity matching a specified condition without tracking.
        EVOwner? evOwner = await context.EVOwners
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Email == command.Email, cancellationToken);

        // Checks if the event owner is null before proceeding

        if (evOwner is null)
        {
            return Result.Failure<LoginEVOwnerResponse>(EVOwnerErrors.NotFoundByEmail);
        // Checks if the event owner is not active before proceeding
        }

        if (!evOwner.IsActive)
        {
            return Result.Failure<LoginEVOwnerResponse>(EVOwnerErrors.AccountDeactivated);
        }

        bool verified = passwordHasher.Verify(command.Password, evOwner.PasswordHash);

        // Checks if the verification has not been completed yet

        if (!verified)
        {
            return Result.Failure<LoginEVOwnerResponse>(EVOwnerErrors.NotFoundByEmail);
        }

        string token = tokenProvider.Create(evOwner);

        var response = new LoginEVOwnerResponse
        {
            AccessToken = token,
            NIC = evOwner.NIC,
        };

        return response;
    }
}
