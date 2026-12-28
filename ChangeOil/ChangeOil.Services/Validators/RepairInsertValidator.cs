using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class RepairInsertValidator : AbstractValidator<RepairInsertRequest>
    {
        public RepairInsertValidator()
        {
            RuleFor(x => x.AppointmentId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectAppointment);

            RuleFor(x => x.ProblemDescription)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldProblemDescription))
                .MaximumLength(1000).WithMessage(_ => Messages.MaxLength(Messages.FieldProblemDescription, 1000));

            RuleFor(x => x.EstimatedDaysMin)
                .InclusiveBetween(1, 60).WithMessage(_ => Messages.EstimatedDaysRange);

            RuleFor(x => x.EstimatedDaysMax)
                .InclusiveBetween(1, 60).WithMessage(_ => Messages.EstimatedDaysRange)
                .GreaterThanOrEqualTo(x => x.EstimatedDaysMin).WithMessage(_ => Messages.EstimatedDaysOrder);
        }
    }
}
