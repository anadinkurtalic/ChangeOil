using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    /// <summary>Rules shared by the insert and update validators of vehicles.</summary>
    public static class VehicleRules
    {
        public const int MinYear = 1950;

        public const int MaxImageMegabytes = 2;

        // Letters (including Č, Ć, Š, Đ, Ž), digits, spaces and dashes; starts and ends with a letter or digit.
        private const string LicensePlatePattern = @"^[\p{L}\p{N}][\p{L}\p{N} \-]{2,13}[\p{L}\p{N}]$";

        // Base64 needs about 4 characters for every 3 bytes.
        private const int MaxImageBase64Length = MaxImageMegabytes * 1024 * 1024 / 3 * 4 + 4;

        public static void Apply<T>(
            AbstractValidator<T> validator,
            System.Linq.Expressions.Expression<Func<T, int>> brandId,
            System.Linq.Expressions.Expression<Func<T, string>> model,
            System.Linq.Expressions.Expression<Func<T, string>> licensePlate,
            System.Linq.Expressions.Expression<Func<T, int>> fuelTypeId,
            System.Linq.Expressions.Expression<Func<T, int>> year,
            System.Linq.Expressions.Expression<Func<T, string?>> image)
        {
            validator.RuleFor(brandId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectVehicleBrand);

            validator.RuleFor(model)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldModel))
                .MaximumLength(50).WithMessage(_ => Messages.MaxLength(Messages.FieldModel, 50));

            validator.RuleFor(licensePlate)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldLicensePlate))
                .Matches(LicensePlatePattern).WithMessage(_ => Messages.InvalidLicensePlate);

            validator.RuleFor(fuelTypeId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectFuelType);

            validator.RuleFor(year)
                .Must(y => y >= MinYear && y <= DateTime.UtcNow.Year + 1)
                .WithMessage(_ => Messages.YearRange(MinYear, DateTime.UtcNow.Year + 1));

            validator.RuleFor(image)
                .Must(i => i == null || i.Length <= MaxImageBase64Length)
                .WithMessage(_ => Messages.ImageTooLarge(MaxImageMegabytes));
        }
    }
}
