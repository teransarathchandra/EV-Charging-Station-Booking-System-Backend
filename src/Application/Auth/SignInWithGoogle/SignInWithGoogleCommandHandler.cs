/*
 * -----------------------------------------------------------
 * File:     SignInWithGoogleCommandHandler.cs
 * Purpose:  Handles commands for Google OAuth authentication.
 * Author:   Prashan Samarathunge
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Auth.SignInWithGoogle;

// Handles the sign-in process with Google, verifying tokens and returning authentication tokens.

internal sealed class SignInWithGoogleCommandHandler(
    IGoogleTokenVerifier googleTokenVerifier,
    IApplicationDbContext context,
    ITokenProvider tokenProvider) : ICommandHandler<SignInWithGoogleCommand, AuthTokenResponse>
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

        // Asynchronously retrieves the first EVOwner with included ExternalLogins matching a specific condition or null if none found

        EVOwner? existingEVOwner = await context.EVOwners
            .Include(e => e.ExternalLogins)
            .FirstOrDefaultAsync(e => e.ExternalLogins != null && e.ExternalLogins.Any(l => l.Provider == "Google" && l.ProviderUserId == payload.Email), cancellationToken);

        // Assigns existingEVOwner to the first matching EVOwner from the database or null if none found, including related ExternalLogins asynchronously

        existingEVOwner ??= await context.EVOwners
            .Include(e => e.ExternalLogins)
            .FirstOrDefaultAsync(e => e.Email == payload.Email, cancellationToken);

        // Checks if the existing EVOwner object is null before proceeding

        if (existingEVOwner is null)
        {
            EVOwner newEVOwner = CreateNewEVOwnerFromGoogle(payload);
            context.EVOwners.Add(newEVOwner);
            await context.SaveChangesAsync(cancellationToken);

            string token = tokenProvider.Create(newEVOwner);
            return new AuthTokenResponse
            {
                AccessToken = token,
                ExpiresInSeconds = 3600,
                User = new AuthTokenResponse.UserInfo
                {
                    Id = newEVOwner.NIC,
                    FirstName = newEVOwner.FirstName,
                    LastName = newEVOwner.LastName,
                    Email = newEVOwner.Email,
                    Role = EVOwnerRoleNames.EVOwner,
                    PictureUrl = newEVOwner.ExternalLogins?.FirstOrDefault(l => l.Provider == "Google")?.PictureUrl ?? string.Empty
                }
            };
        }
        else
        {
            var googleLogin = ExternalLogin.Google(
                googleUserId: payload.Email,
                email: payload.Email,
                pictureUrl: payload.Picture,
                givenName: payload.GivenName,
                familyName: payload.FamilyName,
                isEmailVerified: payload.EmailVerified);

            existingEVOwner.UpdateExternalLogin(googleLogin);

            // Updates the owner's first name if it is not already set and a new value is provided

            // Update profile information if available and not set
            if (string.IsNullOrWhiteSpace(existingEVOwner.FirstName) && !string.IsNullOrWhiteSpace(payload.GivenName))
            {
                // Note: We can't update these directly as EVOwner may not have public setters
                // This would require additional domain methods for updating profile from external sources
            }

            await context.SaveChangesAsync(cancellationToken);

            string token = tokenProvider.Create(existingEVOwner);
            return new AuthTokenResponse
            {
                AccessToken = token,
                ExpiresInSeconds = 3600,
                User = new AuthTokenResponse.UserInfo
                {
                    Id = existingEVOwner.NIC,
                    FirstName = existingEVOwner.FirstName,
                    LastName = existingEVOwner.LastName,
                    Email = existingEVOwner.Email,
                    Role = EVOwnerRoleNames.EVOwner,
                    PictureUrl = existingEVOwner.ExternalLogins?.FirstOrDefault(l => l.Provider == "Google")?.PictureUrl ?? string.Empty
                }
            };
        // Creates a new EVOwner instance based on the provided Google ID payload
        }
    }

    private static EVOwner CreateNewEVOwnerFromGoogle(GoogleIdPayload payload)
    {
        var evOwner = EVOwner.CreateFromExternalLogin(
            email: payload.Email,
            firstName: payload.GivenName,
            lastName: payload.FamilyName);

        var googleLogin = ExternalLogin.Google(
            googleUserId: payload.Email,
            email: payload.Email,
            pictureUrl: payload.Picture,
            givenName: payload.GivenName,
            familyName: payload.FamilyName,
            isEmailVerified: payload.EmailVerified);

        evOwner.LinkExternalLogin(googleLogin);

        return evOwner;
    }
}
