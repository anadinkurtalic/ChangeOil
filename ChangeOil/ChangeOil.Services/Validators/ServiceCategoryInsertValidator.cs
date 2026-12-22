using ChangeOil.Model.Requests;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ServiceCategoryInsertValidator : AbstractValidator<ServiceCategoryInsertRequest>
    {
        public ServiceCategoryInsertValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Service category name is required.")
                .MinimumLength(2).WithMessage("Service category name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("Service category name can be at most 100 characters long.")
                .Matches(ReferenceDataPatterns.Name)
                .WithMessage("Service category name can only contain letters, spaces and dashes, e.g. Air conditioning.");
        }
    }
}
