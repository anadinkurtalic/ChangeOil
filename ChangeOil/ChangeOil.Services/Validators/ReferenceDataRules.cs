using FluentValidation;

namespace ChangeOil.Services.Validators
{
    /// <summary>
    /// Shared rules for the English and Bosnian names of translated reference data (countries, fuel types,
    /// service categories, tags).
    /// </summary>
    internal static class ReferenceDataRules
    {
        public const string EnglishName = "Name (English)";
        public const string BosnianName = "Name (Bosnian)";

        public static IRuleBuilderOptions<T, string> ValidReferenceName<T>(
            this IRuleBuilder<T, string> rule,
            string fieldName,
            string pattern,
            string allowedCharacters,
            string example)
        {
            return rule
                .NotEmpty().WithMessage($"{fieldName} is required.")
                .MinimumLength(2).WithMessage($"{fieldName} must be at least 2 characters long.")
                .MaximumLength(100).WithMessage($"{fieldName} can be at most 100 characters long.")
                .Matches(pattern).WithMessage($"{fieldName} can only contain {allowedCharacters}, e.g. {example}.");
        }
    }
}
