using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class CityUpdateValidator : AbstractValidator<CityUpdateRequest>
    {
        public CityUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("City name is required.")
                .MinimumLength(2).WithMessage("City name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("City name can be at most 100 characters long.")
                .Matches(ReferenceDataPatterns.Name)
                .WithMessage("City name can only contain letters, spaces and dashes, e.g. Široki Brijeg.");

            RuleFor(x => x.CountryId)
                .GreaterThan(0).WithMessage("Select a country.");
        }
    }
}
