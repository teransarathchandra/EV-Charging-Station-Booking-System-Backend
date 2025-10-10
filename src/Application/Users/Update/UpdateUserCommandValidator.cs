/*
 * -----------------------------------------------------------
 * File:     UpdateUserCommandValidator.cs
 * Purpose:  Validates commands for updating user information.
 * Author:   Prashan Samarathunge
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using FluentValidation;

namespace Application.Users.Update;

// Validates the UpdateUserCommand to ensure it meets all required criteria before processing

internal sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(u => u.UserId)
            .NotEmpty()
            .WithMessage("User ID is required");

        RuleFor(u => u.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email format");

        RuleFor(u => u.FirstName)
            .NotEmpty()
            .WithMessage("First name is required")
            .MaximumLength(50)
            .WithMessage("First name must not exceed 50 characters");

        RuleFor(u => u.LastName)
            .NotEmpty()
            .WithMessage("Last name is required")
            .MaximumLength(50)
            .WithMessage("Last name must not exceed 50 characters");

        RuleFor(u => u.RoleId)
            .NotEmpty()
            .WithMessage("Role is required");

        // Validates that the Password property has at least 6 characters when the specified condition is met

        RuleFor(u => u.Password)
            .MinimumLength(6)
            .WithMessage("Password must be at least 6 characters")
            .When(u => !string.IsNullOrWhiteSpace(u.Password));
    }
}
