using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class FuelTypeInsertValidator : AbstractValidator<FuelTypeInsertRequest>
    {
        public FuelTypeInsertValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(() => Messages.FieldNameEn, "Plug-in hybrid");
            RuleFor(x => x.NameBs).ValidReferenceName(() => Messages.FieldNameBs, "Plug-in hibrid");
        }
    }
}
