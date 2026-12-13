using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class UserInsertValidator : AbstractValidator<UserInsertRequest>
    {
        public UserInsertValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(50).WithMessage("Ime može imati najviše 50 znakova.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(50).WithMessage("Prezime može imati najviše 50 znakova.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Unesite validnu email adresu, npr. ime@domena.ba.")
                .MaximumLength(100).WithMessage("Email može imati najviše 100 znakova.");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Korisničko ime je obavezno.")
                .MinimumLength(3).WithMessage("Korisničko ime mora imati najmanje 3 znaka.")
                .MaximumLength(100).WithMessage("Korisničko ime može imati najviše 100 znakova.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Lozinka je obavezna.")
                .MinimumLength(6).WithMessage("Lozinka mora imati najmanje 6 znakova.")
                .MaximumLength(100).WithMessage("Lozinka može imati najviše 100 znakova.");

            RuleFor(x => x.PhoneNumber)
                .Matches(UserValidationPatterns.PhoneNumber).WithMessage(UserValidationPatterns.PhoneNumberMessage)
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
        }
    }
}
