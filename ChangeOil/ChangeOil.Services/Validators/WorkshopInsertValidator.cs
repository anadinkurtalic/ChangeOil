using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class WorkshopInsertValidator : AbstractValidator<WorkshopInsertRequest>
    {
        public WorkshopInsertValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldName))
                .MinimumLength(2).WithMessage(_ => Messages.MinLength(Messages.FieldName, 2))
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldName, 100));

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage(_ => Messages.MaxLength(Messages.FieldDescription, 1000));

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldAddress))
                .MaximumLength(200).WithMessage(_ => Messages.MaxLength(Messages.FieldAddress, 200));

            RuleFor(x => x.CityId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectCity);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90).WithMessage(_ => Messages.LatitudeRange);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180).WithMessage(_ => Messages.LongitudeRange);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldPhone))
                .Matches(UserValidationPatterns.PhoneNumber).WithMessage(_ => Messages.InvalidPhone);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldEmail))
                .EmailAddress().WithMessage(_ => Messages.InvalidEmail)
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldEmail, 100));

            RuleFor(x => x.ClosesAt)
                .GreaterThan(x => x.OpensAt).WithMessage(_ => Messages.OpeningBeforeClosing);

            RuleFor(x => x.TagIds)
                .NotEmpty().WithMessage(_ => Messages.SelectAtLeastOneTag);

            RuleFor(x => x.ServiceCategoryIds)
                .NotEmpty().WithMessage(_ => Messages.SelectAtLeastOneService);

            RuleFor(x => x.Employee).SetValidator(new WorkshopEmployeeValidator());
        }
    }
}
