using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ReviewInsertValidator : AbstractValidator<ReviewInsertRequest>
    {
        public ReviewInsertValidator()
        {
            RuleFor(x => x.RepairId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectRepair);

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage(_ => Messages.RatingRange);

            RuleFor(x => x.Comment)
                .MaximumLength(1000).WithMessage(_ => Messages.MaxLength(Messages.FieldComment, 1000));
        }
    }
}
