using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class RepairFinishValidator : AbstractValidator<RepairFinishRequest>
    {
        public RepairFinishValidator()
        {
            RuleFor(x => x.LabourPrice)
                .GreaterThan(0).WithMessage(_ => Messages.LabourPriceRange)
                .LessThanOrEqualTo(100000).WithMessage(_ => Messages.LabourPriceRange)
                .PrecisionScale(10, 2, true).WithMessage(_ => Messages.LabourPriceRange);
        }
    }
}
