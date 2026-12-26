using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class FuelTypeUpdateValidator : AbstractValidator<FuelTypeUpdateRequest>
    {
        public FuelTypeUpdateValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(() => Messages.FieldNameEn, "Plug-in hybrid");
            RuleFor(x => x.NameBs).ValidReferenceName(() => Messages.FieldNameBs, "Plug-in hibrid");
        }
    }
}
