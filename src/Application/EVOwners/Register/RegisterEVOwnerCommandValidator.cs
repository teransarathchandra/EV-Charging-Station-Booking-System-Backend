/*
 * -----------------------------------------------------------
 * File:     RegisterEVOwnerCommandValidator.cs
 * Purpose:  Validates commands for registering new EV owners.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.EVOwners.Register;

// Validates the RegisterEVOwnerCommand to ensure it meets required criteria before processing

internal sealed class RegisterEVOwnerCommandValidator : AbstractValidator<RegisterEVOwnerCommand>
{
    public RegisterEVOwnerCommandValidator()
    {
        RuleFor(c => c.NIC)
            .NotEmpty()
            .MaximumLength(20)
            .WithMessage("NIC is required and must not exceed 20 characters");

        RuleFor(c => c.FirstName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("First name is required and must not exceed 100 characters");

        RuleFor(c => c.LastName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Last name is required and must not exceed 100 characters");

        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255)
            .WithMessage("A valid email address is required");

        RuleFor(c => c.PhoneNumber)
            .NotEmpty()
            .MaximumLength(20)
            .WithMessage("Phone number is required and must not exceed 20 characters");

        RuleFor(c => c.Password)
            .NotEmpty()
            .MinimumLength(8)
            .WithMessage("Password is required and must be at least 8 characters long");
    }
}
