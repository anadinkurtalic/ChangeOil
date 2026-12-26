using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ServiceCategoryInsertValidator : AbstractValidator<ServiceCategoryInsertRequest>
    {
        public ServiceCategoryInsertValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(
                ReferenceDataRules.EnglishName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Air conditioning");

            RuleFor(x => x.NameBs).ValidReferenceName(
                ReferenceDataRules.BosnianName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Klima uređaj");
        }
    }
}
