using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class TagUpdateValidator : AbstractValidator<TagUpdateRequest>
    {
        public TagUpdateValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(() => Messages.FieldNameEn, "VW Group specialist", allowDigits: true);
            RuleFor(x => x.NameBs).ValidReferenceName(() => Messages.FieldNameBs, "Specijalist za VW grupu", allowDigits: true);
        }
    }
}
