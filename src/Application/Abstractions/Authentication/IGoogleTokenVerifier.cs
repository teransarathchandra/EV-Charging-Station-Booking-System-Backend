using SharedKernel;

namespace Application.Abstractions.Authentication;

public interface IGoogleTokenVerifier
{
    Task<Result<GoogleIdPayload>> VerifyIdTokenAsync(string idToken, CancellationToken cancellationToken = default);
}

public sealed record GoogleIdPayload(
    string Email,
    bool EmailVerified,
    string Name,
    string GivenName,
    string FamilyName,
    string Picture);