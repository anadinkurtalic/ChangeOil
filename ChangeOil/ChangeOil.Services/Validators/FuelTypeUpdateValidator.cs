using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class FuelTypeUpdateValidator : AbstractValidator<FuelTypeUpdateRequest>
    {
        public FuelTypeUpdateValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(
                ReferenceDataRules.EnglishName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Plug-in hybrid");

            RuleFor(x => x.NameBs).ValidReferenceName(
                ReferenceDataRules.BosnianName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Plug-in hibrid");
        }
    }
}
