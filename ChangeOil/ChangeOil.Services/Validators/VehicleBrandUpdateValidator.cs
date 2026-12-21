using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class VehicleBrandUpdateValidator : AbstractValidator<VehicleBrandUpdateRequest>
    {
        public VehicleBrandUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Vehicle brand name is required.")
                .MinimumLength(2).WithMessage("Vehicle brand name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("Vehicle brand name can be at most 100 characters long.")
                .Matches(ReferenceDataPatterns.BrandName)
                .WithMessage("Vehicle brand name can only contain letters, digits, spaces and dashes, e.g. Mercedes-Benz.");
        }
    }
}
