using ClientManagementAPI.CQRS.Commands;
using FluentValidation;

namespace ClientManagementAPI.CQRS.Validators
{
    public class CreateClientCommandValidator
    : AbstractValidator<CreateClientCommand>
    {
        public CreateClientCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Invalid email address.");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone is required.");
        }
    }
}

