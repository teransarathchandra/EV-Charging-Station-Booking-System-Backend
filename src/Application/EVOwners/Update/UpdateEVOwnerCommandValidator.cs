using Application.Abstractions.Authentication;
using FluentValidation;

namespace Application.EVOwners.Update;

internal sealed class UpdateEVOwnerCommandValidator : AbstractValidator<UpdateEVOwnerCommand>
{
    public UpdateEVOwnerCommandValidator(IUserContext userContext)
    {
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