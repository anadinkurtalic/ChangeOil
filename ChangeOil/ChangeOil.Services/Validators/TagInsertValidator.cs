using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class TagInsertValidator : AbstractValidator<TagInsertRequest>
    {
        public TagInsertValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tag name is required.")
                .MinimumLength(2).WithMessage("Tag name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("Tag name can be at most 100 characters long.")
                .Matches(ReferenceDataPatterns.BrandName)
                .WithMessage("Tag name can only contain letters, digits, spaces and dashes, e.g. VW Group specialist.");
        }
    }
}
