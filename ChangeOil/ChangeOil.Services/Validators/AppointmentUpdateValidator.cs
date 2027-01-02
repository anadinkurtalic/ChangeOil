using ChangeOil.Model.Requests;
using ChangeOil.Services.Database;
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

            // "Other" says nothing about the work, so the client has to describe it.
            RuleFor(x => x.Note)
                .NotEmpty().WithMessage(_ => Messages.NoteRequiredForOther)
                .When(x => x.ServiceCategoryId == ServiceCategory.OtherId);
        }
    }
}
