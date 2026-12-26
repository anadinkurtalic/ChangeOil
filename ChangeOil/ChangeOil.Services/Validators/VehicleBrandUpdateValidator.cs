using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class VehicleBrandUpdateValidator : AbstractValidator<VehicleBrandUpdateRequest>
    {
        public VehicleBrandUpdateValidator()
        {
            RuleFor(x => x.Name).ValidReferenceName(() => Messages.FieldVehicleBrandName, "Mercedes-Benz", allowDigits: true);
        }
    }
}
