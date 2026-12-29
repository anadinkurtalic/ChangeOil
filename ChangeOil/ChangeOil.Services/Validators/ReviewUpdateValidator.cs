using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ReviewUpdateValidator : AbstractValidator<ReviewUpdateRequest>
    {
        public ReviewUpdateValidator()
        {
            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage(_ => Messages.RatingRange);

            RuleFor(x => x.Comment)
                .MaximumLength(1000).WithMessage(_ => Messages.MaxLength(Messages.FieldComment, 1000));
        }
    }
}
