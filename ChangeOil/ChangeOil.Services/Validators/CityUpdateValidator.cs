using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class CityUpdateValidator : AbstractValidator<CityUpdateRequest>
    {
        public CityUpdateValidator()
        {
            RuleFor(x => x.Name).ValidReferenceName(() => Messages.FieldCityName, "Široki Brijeg");

            RuleFor(x => x.CountryId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectCountry);
        }
    }
}
