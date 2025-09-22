using Application.Abstractions.Messaging;

namespace Application.Auth.SignInWithGoogle;

public sealed record SignInWithGoogleCommand(string IdToken) : ICommand<AuthTokenResponse>;