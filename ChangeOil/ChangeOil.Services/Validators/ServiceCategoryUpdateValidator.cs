using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ServiceCategoryUpdateValidator : AbstractValidator<ServiceCategoryUpdateRequest>
    {
        public ServiceCategoryUpdateValidator()
        {
            RuleFor(x => x.NameEn).ValidReferenceName(() => Messages.FieldNameEn, "Air conditioning");
            RuleFor(x => x.NameBs).ValidReferenceName(() => Messages.FieldNameBs, "Klima uređaj");
        }
    }
}
