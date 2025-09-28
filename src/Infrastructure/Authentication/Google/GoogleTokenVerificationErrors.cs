using SharedKernel;

namespace Infrastructure.Authentication.Google;

internal static class GoogleTokenVerificationErrors
{
    public static readonly Error InvalidToken = Error.Failure(
        "GoogleTokenVerification.InvalidToken",
        "The provided Google ID token is invalid or expired");

    public static readonly Error EmailMissing = Error.Failure(
        "GoogleTokenVerification.EmailMissing",
        "The Google ID token does not contain an email address");

    public static readonly Error EmailNotVerified = Error.Failure(
        "GoogleTokenVerification.EmailNotVerified",
        "The email address in the Google ID token is not verified");

    public static readonly Error VerificationFailed = Error.Failure(
        "GoogleTokenVerification.VerificationFailed",
        "Failed to verify the Google ID token");
}