/*
 * -----------------------------------------------------------
 * File:     SignInWithGoogleCommandHandler.cs
 * Purpose:  Handles commands for Google OAuth authentication.
 * Author:   Prashan Samarathunge
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using System;
using System.Linq;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.UserRoles;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Auth.SignInWithGoogle;

// Handles the sign-in process with Google, verifying tokens and returning authentication tokens.

internal sealed class SignInWithGoogleCommandHandler(
    IGoogleTokenVerifier googleTokenVerifier,
    IApplicationDbContext context,
    ITokenProvider tokenProvider,
    IPasswordHasher passwordHasher) : ICommandHandler<SignInWithGoogleCommand, AuthTokenResponse>
{
    public async Task<Result<AuthTokenResponse>> Handle(SignInWithGoogleCommand command, CancellationToken cancellationToken)
    {
        Result<GoogleIdPayload> verificationResult = await googleTokenVerifier.VerifyIdTokenAsync(command.IdToken, cancellationToken);
        // Checks if the verification result indicates a failure before proceeding
        if (verificationResult.IsFailure)
        {
            return Result.Failure<AuthTokenResponse>(verificationResult.Error);
        }

        GoogleIdPayload payload = verificationResult.Value;

        User? existingUser = await context.Users
            .Include(u => u.ExternalLogins)
            .FirstOrDefaultAsync(u => u.ExternalLogins != null && u.ExternalLogins.Any(l => l.Provider == "Google" && l.ProviderUserId == payload.Email), cancellationToken);

        existingUser ??= await context.Users
            .Include(u => u.ExternalLogins)
            .FirstOrDefaultAsync(u => u.Email == payload.Email, cancellationToken);

        if (existingUser is not null)
        {
            return await SignInExistingStaffAsync(existingUser, payload, cancellationToken);
        }

        return await CreateStationOperatorFromGoogleAsync(payload, cancellationToken);
    }

    private async Task<Result<AuthTokenResponse>> SignInExistingStaffAsync(
        User user,
        GoogleIdPayload payload,
        CancellationToken cancellationToken)
    {
        UserRole? userRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Id == user.UserRoleId, cancellationToken);

        if (userRole is null)
        {
            return Result.Failure<AuthTokenResponse>(UserErrors.RoleNotFound);
        }

        if (userRole.IsStationOperator() && !user.IsActive)
        {
            return Result.Failure<AuthTokenResponse>(
                Error.Forbidden("User.NotActive", "Station operator account is not yet approved by backoffice"));
        }

        ExternalLogin googleLogin = CreateGoogleExternalLogin(payload);

        user.UpdateExternalLogin(googleLogin);

        if (string.IsNullOrWhiteSpace(user.FirstName) && !string.IsNullOrWhiteSpace(payload.GivenName))
        {
            user.FirstName = payload.GivenName;
        }

        if (string.IsNullOrWhiteSpace(user.LastName) && !string.IsNullOrWhiteSpace(payload.FamilyName))
        {
            user.LastName = payload.FamilyName;
        }

        user.UpdateLastLogin();

        await context.SaveChangesAsync(cancellationToken);

        string token = tokenProvider.Create(user, userRole.Name);

        return new AuthTokenResponse
        {
            AccessToken = token,
            ExpiresInSeconds = 3600,
            User = new AuthTokenResponse.UserInfo
            {
                Id = user.Id.ToString(),
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = userRole.Name,
                PictureUrl = user.ExternalLogins?.FirstOrDefault(l => l.Provider == "Google")?.PictureUrl ?? string.Empty
            }
        };
    }

    private async Task<Result<AuthTokenResponse>> CreateStationOperatorFromGoogleAsync(
        GoogleIdPayload payload,
        CancellationToken cancellationToken)
    {
        UserRole? stationOperatorRole = await context.UserRoles
            .AsNoTracking()
            .SingleOrDefaultAsync(ur => ur.Name == UserRole.RoleNames.StationOperator, cancellationToken);

        if (stationOperatorRole is null)
        {
            return Result.Failure<AuthTokenResponse>(UserErrors.RoleNotFound);
        }

        string firstName = GetFirstNameFromPayload(payload);
        string lastName = GetLastNameFromPayload(payload, firstName);

        var user = new User(firstName, lastName, payload.Email, stationOperatorRole.Id, passwordHasher.Hash(Guid.NewGuid().ToString()))
        {
            IsActive = true
        };

        user.LinkExternalLogin(CreateGoogleExternalLogin(payload));
        user.UpdateLastLogin();
        user.Raise(new UserRegisteredDomainEvent(user.Id));

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        string token = tokenProvider.Create(user, stationOperatorRole.Name);

        return new AuthTokenResponse
        {
            AccessToken = token,
            ExpiresInSeconds = 3600,
            User = new AuthTokenResponse.UserInfo
            {
                Id = user.Id.ToString(),
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = stationOperatorRole.Name,
                PictureUrl = user.ExternalLogins?.FirstOrDefault(l => l.Provider == "Google")?.PictureUrl ?? string.Empty
            }
        };
    }

    private static ExternalLogin CreateGoogleExternalLogin(GoogleIdPayload payload)
    {
        return ExternalLogin.Google(
            googleUserId: payload.Email,
            email: payload.Email,
            pictureUrl: payload.Picture,
            givenName: payload.GivenName,
            familyName: payload.FamilyName,
            isEmailVerified: payload.EmailVerified);
    }

    private static string GetFirstNameFromPayload(GoogleIdPayload payload)
    {
        if (!string.IsNullOrWhiteSpace(payload.GivenName))
        {
            return payload.GivenName;
        }

        if (!string.IsNullOrWhiteSpace(payload.Name))
        {
            string[] parts = payload.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0)
            {
                return parts[0];
            }
        }

        string emailLocalPart = payload.Email.Contains('@')
            ? payload.Email.Split('@')[0]
            : payload.Email;

        return string.IsNullOrWhiteSpace(emailLocalPart) ? payload.Email : emailLocalPart;
    }

    private static string GetLastNameFromPayload(GoogleIdPayload payload, string fallbackFirstName)
    {
        if (!string.IsNullOrWhiteSpace(payload.FamilyName))
        {
            return payload.FamilyName;
        }

        if (!string.IsNullOrWhiteSpace(payload.Name))
        {
            string[] parts = payload.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1)
            {
                return string.Join(' ', parts.Skip(1));
            }
        }

        return fallbackFirstName;
    }
}
