/*
 * -----------------------------------------------------------
 * File:     UpdateEVOwnerCommandValidator.cs
 * Purpose:  Validates commands for updating EV owner information.
 * Author:   Dulanga Wimalagunasekara
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Authentication;
using FluentValidation;

namespace Application.EVOwners.Update;

// Validates the UpdateEVOwnerCommand using user context information

internal sealed class UpdateEVOwnerCommandValidator : AbstractValidator<UpdateEVOwnerCommand>
{
    public UpdateEVOwnerCommandValidator(IUserContext userContext)
    {
        // Validates that the CurrentNIC property meets specific criteria using a custom rule.
        RuleFor(x => x.CurrentNIC)
            .Must(nic => !userContext.IsEVOwner || userContext.UserIdentifier == nic)
            .WithMessage("You can only update your own profile");
            
        RuleFor(x => x.NIC)
            .NotEmpty()
            .WithMessage("NIC is required");
            
        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Valid email is required");
    }
}
