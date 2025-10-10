/*
 * -----------------------------------------------------------
 * File:     SignInWithGoogleCommandValidator.cs
 * Purpose:  Validates commands for Google OAuth authentication.
 * Author:   Prashan Samarathunge
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.Auth.SignInWithGoogle;

// Validates the SignInWithGoogleCommand to ensure correct data before processing

internal sealed class SignInWithGoogleCommandValidator : AbstractValidator<SignInWithGoogleCommand>
{
    public SignInWithGoogleCommandValidator()
    {
        RuleFor(c => c.IdToken)
            .NotEmpty()
            .WithMessage("Google ID token is required");
    }
}
