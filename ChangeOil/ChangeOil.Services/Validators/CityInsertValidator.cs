using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class CityInsertValidator : AbstractValidator<CityInsertRequest>
    {
        public CityInsertValidator()
        {
            RuleFor(x => x.Name).ValidReferenceName(() => Messages.FieldCityName, "Široki Brijeg");

            RuleFor(x => x.CountryId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectCountry);
        }
    }
}
