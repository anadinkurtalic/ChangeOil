using ChangeOil.Model.Requests;
using ChangeOil.Services.Resources;
using FluentValidation;

namespace ChangeOil.Services.Validators
{
    public class ReplacementVehicleReservationValidator : AbstractValidator<ReplacementVehicleReservationRequest>
    {
        public const int MaxDays = 30;

        public ReplacementVehicleReservationValidator()
        {
            RuleFor(x => x.ReplacementVehicleId)
                .GreaterThan(0).WithMessage(_ => Messages.SelectReplacementVehicle);

            RuleFor(x => x.DateFrom)
                .GreaterThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Now)).WithMessage(_ => Messages.ReservationInPast);

            RuleFor(x => x.DateTo)
                .GreaterThanOrEqualTo(x => x.DateFrom).WithMessage(_ => Messages.ReservationDatesOrder)
                .Must((x, dateTo) => dateTo.DayNumber - x.DateFrom.DayNumber + 1 <= MaxDays).WithMessage(_ => Messages.ReservationTooLong);
        }
    }
}
