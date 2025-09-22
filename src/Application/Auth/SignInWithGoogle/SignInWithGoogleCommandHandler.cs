using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.EVOwners;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Auth.SignInWithGoogle;

internal sealed class SignInWithGoogleCommandHandler(
    IGoogleTokenVerifier googleTokenVerifier,
    IApplicationDbContext context,
    ITokenProvider tokenProvider) : ICommandHandler<SignInWithGoogleCommand, AuthTokenResponse>
{
    public async Task<Result<AuthTokenResponse>> Handle(SignInWithGoogleCommand command, CancellationToken cancellationToken)
    {
        Result<GoogleIdPayload> verificationResult = await googleTokenVerifier.VerifyIdTokenAsync(command.IdToken, cancellationToken);
        if (verificationResult.IsFailure)
        {
            return Result.Failure<AuthTokenResponse>(verificationResult.Error);
        }

        GoogleIdPayload payload = verificationResult.Value;

        EVOwner? existingEVOwner = await context.EVOwners
            .Include(e => e.ExternalLogins)
            .FirstOrDefaultAsync(e => e.ExternalLogins != null && e.ExternalLogins.Any(l => l.Provider == "Google" && l.ProviderUserId == payload.Email), cancellationToken);

        existingEVOwner ??= await context.EVOwners
            .Include(e => e.ExternalLogins)
            .FirstOrDefaultAsync(e => e.Email == payload.Email, cancellationToken);

        if (existingEVOwner is null)
        {
            EVOwner newEVOwner = CreateNewEVOwnerFromGoogle(payload);
            context.EVOwners.Add(newEVOwner);
            await context.SaveChangesAsync(cancellationToken);

            string token = tokenProvider.Create(newEVOwner);
            return new AuthTokenResponse
            {
                AccessToken = token,
                User = new AuthTokenResponse.UserInfo
                {
                    Id = newEVOwner.Id,
                    FirstName = newEVOwner.FirstName,
                    LastName = newEVOwner.LastName,
                    Email = newEVOwner.Email
                }
            };
        }
        else
        {
            var googleLogin = ExternalLogin.Google(
                googleUserId: payload.Email,
                email: payload.Email,
                isEmailVerified: payload.EmailVerified);

            existingEVOwner.UpdateExternalLogin(googleLogin);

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
                User = new AuthTokenResponse.UserInfo
                {
                    Id = existingEVOwner.Id,
                    FirstName = existingEVOwner.FirstName,
                    LastName = existingEVOwner.LastName,
                    Email = existingEVOwner.Email
                }
            };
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
            isEmailVerified: payload.EmailVerified);

        evOwner.LinkExternalLogin(googleLogin);

        return evOwner;
    }
}