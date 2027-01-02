using ChangeOil.Model.Requests;
using ChangeOil.Services.Database;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    /// <summary>Format rules; which fields are required for clients and workshops is checked in the service.</summary>
    public class AppointmentInsertValidator : AbstractValidator<AppointmentInsertRequest>
    {
        public AppointmentInsertValidator()
        {
            RuleFor(x => x.ServiceCategoryId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectService);

            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage(_ => Messages.MaxLength(Messages.FieldNote, 500));

            // "Other" says nothing about the work, so the client has to describe it.
            RuleFor(x => x.Note)
                .NotEmpty().WithMessage(_ => Messages.NoteRequiredForOther)
                .When(x => x.ServiceCategoryId == ServiceCategory.OtherId);

            RuleFor(x => x.WalkInCustomerName)
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldCustomerName, 100));

            RuleFor(x => x.WalkInCustomerPhone)
                .Matches(UserValidationPatterns.PhoneNumber).WithMessage(_ => Messages.InvalidPhone)
                .When(x => !string.IsNullOrWhiteSpace(x.WalkInCustomerPhone));

            RuleFor(x => x.WalkInVehicleDescription)
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldVehicleDescription, 100));

            RuleFor(x => x.WalkInLicensePlate)
                .Matches(VehicleRules.LicensePlatePattern).WithMessage(_ => Messages.InvalidLicensePlate)
                .When(x => !string.IsNullOrWhiteSpace(x.WalkInLicensePlate));
        }
    }
}
