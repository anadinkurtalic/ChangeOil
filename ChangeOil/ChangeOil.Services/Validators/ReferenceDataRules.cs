using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    /// <summary>
    /// Shared rules for names of reference data. Messages are created when the request is validated,
    /// so they are in the language of that request.
    /// </summary>
    internal static class ReferenceDataRules
    {
        public static IRuleBuilderOptions<T, string> ValidReferenceName<T>(
            this IRuleBuilder<T, string> rule,
            Func<string> fieldName,
            string example,
            bool allowDigits = false)
        {
            return rule
                .NotEmpty().WithMessage(_ => Messages.Required(fieldName()))
                .MinimumLength(2).WithMessage(_ => Messages.MinLength(fieldName(), 2))
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(fieldName(), 100))
                .Matches(allowDigits ? ReferenceDataPatterns.BrandName : ReferenceDataPatterns.Name)
                .WithMessage(_ => allowDigits
                    ? Messages.LettersAndDigits(fieldName(), example)
                    : Messages.LettersOnly(fieldName(), example));
        }
    }
}
