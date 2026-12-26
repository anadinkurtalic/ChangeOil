using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ServiceCategoryInsertValidator : AbstractValidator<ServiceCategoryInsertRequest>
    {
        public ServiceCategoryInsertValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(() => Messages.FieldNameEn, "Air conditioning");
            RuleFor(x => x.NameBs).ValidReferenceName(() => Messages.FieldNameBs, "Klima uređaj");
        }
    }
}
