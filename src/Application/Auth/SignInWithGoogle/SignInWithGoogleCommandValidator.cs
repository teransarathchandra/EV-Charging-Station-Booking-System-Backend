using FluentValidation;

namespace Application.Auth.SignInWithGoogle;

internal sealed class SignInWithGoogleCommandValidator : AbstractValidator<SignInWithGoogleCommand>
{
    public SignInWithGoogleCommandValidator()
    {
        RuleFor(c => c.IdToken)
            .NotEmpty()
            .WithMessage("Google ID token is required");
    }
}