using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class FuelTypeUpdateValidator : AbstractValidator<FuelTypeUpdateRequest>
    {
        public FuelTypeUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Fuel type name is required.")
                .MinimumLength(2).WithMessage("Fuel type name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("Fuel type name can be at most 100 characters long.")
                .Matches(ReferenceDataPatterns.Name)
                .WithMessage("Fuel type name can only contain letters, spaces and dashes, e.g. Plug-in hybrid.");
        }
    }
}
