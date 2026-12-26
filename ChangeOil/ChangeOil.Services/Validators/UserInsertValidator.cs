using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class UserInsertValidator : AbstractValidator<UserInsertRequest>
    {
        public UserInsertValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldFirstName))
                .MaximumLength(50).WithMessage(_ => Messages.MaxLength(Messages.FieldFirstName, 50));

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldLastName))
                .MaximumLength(50).WithMessage(_ => Messages.MaxLength(Messages.FieldLastName, 50));

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldEmail))
                .EmailAddress().WithMessage(_ => Messages.InvalidEmail)
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldEmail, 100));

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldUsername))
                .MinimumLength(3).WithMessage(_ => Messages.MinLength(Messages.FieldUsername, 3))
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldUsername, 100));

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldPassword))
                .MinimumLength(6).WithMessage(_ => Messages.MinLength(Messages.FieldPassword, 6))
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldPassword, 100));

            RuleFor(x => x.PhoneNumber)
                .Matches(UserValidationPatterns.PhoneNumber).WithMessage(_ => Messages.InvalidPhone)
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
        }
    }
}
