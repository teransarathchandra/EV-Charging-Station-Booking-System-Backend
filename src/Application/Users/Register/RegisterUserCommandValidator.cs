/*
 * -----------------------------------------------------------
 * File:     RegisterUserCommandValidator.cs
 * Purpose:  Validates commands for registering new users.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.Users.Register;

// Validates the RegisterUserCommand to ensure user registration data meets specified rules

internal sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(c => c.FirstName).NotEmpty().MinimumLength(1).MaximumLength(50);
        RuleFor(c => c.LastName).NotEmpty().MinimumLength(1).MaximumLength(50);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.Password).NotEmpty().MinimumLength(8);
    }
}
