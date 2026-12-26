using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class CountryInsertValidator : AbstractValidator<CountryInsertRequest>
    {
        public CountryInsertValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(
                ReferenceDataRules.EnglishName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Bosnia and Herzegovina");

            RuleFor(x => x.NameBs).ValidReferenceName(
                ReferenceDataRules.BosnianName, ReferenceDataPatterns.Name, "letters, spaces and dashes", "Bosna i Hercegovina");
        }
    }
}
