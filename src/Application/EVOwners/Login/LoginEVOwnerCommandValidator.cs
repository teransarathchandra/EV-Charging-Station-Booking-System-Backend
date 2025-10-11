/*
 * -----------------------------------------------------------
 * File:     LoginEVOwnerCommandValidator.cs
 * Purpose:  Validates commands for EV owner authentication and login.
 * Author:   Dulanga Wimalagunasekara
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.EVOwners.Login;

// Validates the LoginEVOwnerCommand to ensure it meets required criteria before processing

internal sealed class LoginEVOwnerCommandValidator : AbstractValidator<LoginEVOwnerCommand>
{
    public LoginEVOwnerCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("A valid email address is required");

        RuleFor(c => c.Password)
            .NotEmpty()
            .WithMessage("Password is required");
    }
}
