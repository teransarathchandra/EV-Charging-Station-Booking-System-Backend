using Application.Abstractions.Authentication;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using SharedKernel;

namespace Infrastructure.Authentication.Google;

// Constructor initializing GoogleTokenVerifier with injected Google OAuth options

internal sealed class GoogleTokenVerifier(IOptions<GoogleOAuthOptions> options) : IGoogleTokenVerifier
{
    private readonly GoogleOAuthOptions _options = options.Value;

    // Asynchronously verifies the provided Google ID token and returns the verification result.

    public async Task<Result<GoogleIdPayload>> VerifyIdTokenAsync(string idToken, CancellationToken cancellationToken = default)
    {
        try
        {
            GoogleJsonWebSignature.Payload payload = await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [_options.ClientId]
                });

            return new GoogleIdPayload(
                Email: payload.Email,
                EmailVerified: payload.EmailVerified,
                Name: payload.Name,
                GivenName: payload.GivenName,
                FamilyName: payload.FamilyName,
                Picture: payload.Picture);
        // Handles exceptions thrown when the JWT token is invalid
        }
        catch (InvalidJwtException)
        {
            return Result.Failure<GoogleIdPayload>(GoogleTokenVerificationErrors.InvalidToken);
        // Handles exceptions that occur within the try block
        }
        catch (Exception)
        {
            return Result.Failure<GoogleIdPayload>(GoogleTokenVerificationErrors.VerificationFailed);
        }
    }
}