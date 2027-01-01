using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ReportSendValidator : AbstractValidator<ReportSendRequest>
    {
        public ReportSendValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_ => Messages.Required(Messages.FieldEmail))
                .EmailAddress().WithMessage(_ => Messages.InvalidEmail)
                .MaximumLength(100).WithMessage(_ => Messages.MaxLength(Messages.FieldEmail, 100));
        }
    }
}
