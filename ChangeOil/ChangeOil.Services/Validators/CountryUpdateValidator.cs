using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class CountryUpdateValidator : AbstractValidator<CountryUpdateRequest>
    {
        public CountryUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Country name is required.")
                .MinimumLength(2).WithMessage("Country name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("Country name can be at most 100 characters long.")
                .Matches(ReferenceDataPatterns.Name)
                .WithMessage("Country name can only contain letters, spaces and dashes, e.g. Bosnia and Herzegovina.");
        }
    }
}
