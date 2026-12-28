using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class PartInsertValidator : AbstractValidator<PartInsertRequest>
    {
        public PartInsertValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldPartName))
                .MinimumLength(2).WithMessage(_ => Messages.MinLength(Messages.FieldPartName, 2))
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldPartName, 100));

            RuleFor(x => x.PartNumber)
                .MaximumLength(50).WithMessage(_ => Messages.MaxLength(Messages.FieldPartNumber, 50));

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage(_ => Messages.PriceRange)
                .LessThanOrEqualTo(100000).WithMessage(_ => Messages.PriceRange)
                .PrecisionScale(10, 2, true).WithMessage(_ => Messages.PriceRange);
        }
    }
}
