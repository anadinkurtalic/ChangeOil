using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ReplacementVehicleInsertValidator : AbstractValidator<ReplacementVehicleInsertRequest>
    {
        public ReplacementVehicleInsertValidator()
        {
            VehicleRules.Apply(this, x => x.VehicleBrandId, x => x.Model, x => x.LicensePlate, x => x.FuelTypeId, x => x.Year, x => x.ImageBase64);
        }
    }
}
