using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class VehicleInsertValidator : AbstractValidator<VehicleInsertRequest>
    {
        public VehicleInsertValidator()
        {
            VehicleRules.Apply(this, x => x.VehicleBrandId, x => x.Model, x => x.LicensePlate, x => x.FuelTypeId, x => x.Year, x => x.ImageBase64);
        }
    }
}
