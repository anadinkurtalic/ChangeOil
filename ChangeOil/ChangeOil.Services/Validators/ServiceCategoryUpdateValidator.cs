using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ServiceCategoryUpdateValidator : AbstractValidator<ServiceCategoryUpdateRequest>
    {
        public ServiceCategoryUpdateValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(
                ReferenceDataRules.EnglishName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Air conditioning");

            RuleFor(x => x.NameBs).ValidReferenceName(
                ReferenceDataRules.BosnianName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Klima uređaj");
        }
    }
}
