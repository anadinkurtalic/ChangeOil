using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class RepairPartInsertValidator : AbstractValidator<RepairPartInsertRequest>
    {
        public RepairPartInsertValidator()
        {
            RuleFor(x => x.PartId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectPart);

            RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 1000).WithMessage(_ => Messages.QuantityRange);
        }
    }
}
