using ChangeOil.Model.Enums;
using ChangeOil.Services.Database;
using ChangeOil.Services.Resources;
using System.Globalization;

namespace ChangeOil.Services
{
    /// <summary>Builds the text of an activity in the language of the request.</summary>
    public static class ActivityText
    {
        public static string Describe(Activity activity)
        {
            return activity.Type switch
            {
                ActivityType.AppointmentBooked => Messages.ActivityAppointmentBooked(activity.ClientName ?? string.Empty, activity.VehicleName ?? string.Empty, FormatTime(activity.AppointmentStartsAt)),
                ActivityType.AppointmentCancelled => Messages.ActivityAppointmentCancelled(activity.ClientName ?? string.Empty, FormatTime(activity.AppointmentStartsAt)),
                ActivityType.RepairFinished => Messages.ActivityRepairFinished(activity.RepairId ?? 0, activity.VehicleName ?? string.Empty),
                ActivityType.PaymentReceived => Messages.ActivityPaymentReceived(
                    (activity.Amount ?? 0).ToString("0.00", CultureInfo.CurrentUICulture),
                    activity.PaymentMethod == PaymentMethod.PayPal ? Messages.PaymentMethodPayPal : Messages.PaymentMethodCash,
                    activity.RepairId ?? 0),
                ActivityType.ReviewAdded => Messages.ActivityReviewAdded(activity.ClientName ?? string.Empty, activity.Rating ?? 0),
                ActivityType.ReplacementReservationCancelled => Messages.ActivityReplacementReservationCancelled(
                    activity.VehicleName ?? string.Empty, activity.RepairId ?? 0, activity.ClientName ?? string.Empty),
                _ => string.Empty
            };
        }

        private static string FormatTime(DateTime? time)
        {
            return time?.ToString("dd.MM.yyyy. HH:mm", CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }
}
