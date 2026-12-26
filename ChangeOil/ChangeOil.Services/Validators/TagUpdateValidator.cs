using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class TagUpdateValidator : AbstractValidator<TagUpdateRequest>
    {
        public TagUpdateValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(
                ReferenceDataRules.EnglishName, ReferenceDataPatterns.BrandName, "letters, digits, spaces and dashes", "VW Group specialist");

            RuleFor(x => x.NameBs).ValidReferenceName(
                ReferenceDataRules.BosnianName, ReferenceDataPatterns.BrandName, "letters, digits, spaces and dashes", "Specijalist za VW grupu");
        }
    }
}
