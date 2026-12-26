using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class CountryUpdateValidator : AbstractValidator<CountryUpdateRequest>
    {
        public CountryUpdateValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(() => Messages.FieldNameEn, "Bosnia and Herzegovina");
            RuleFor(x => x.NameBs).ValidReferenceName(() => Messages.FieldNameBs, "Bosna i Hercegovina");
        }
    }
}
