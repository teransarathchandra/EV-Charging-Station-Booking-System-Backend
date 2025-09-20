using FluentValidation;

namespace Application.EVOwners.Login;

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