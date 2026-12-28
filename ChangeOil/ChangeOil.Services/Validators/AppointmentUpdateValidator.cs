using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class AppointmentUpdateValidator : AbstractValidator<AppointmentUpdateRequest>
    {
        public AppointmentUpdateValidator()
        {
            RuleFor(x => x.ServiceCategoryId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectService);

            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage(_ => Messages.MaxLength(Messages.FieldNote, 500));
        }
    }
}
