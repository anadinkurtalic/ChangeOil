using ChangeOil.Services.Database;

namespace ChangeOil.Services
{
    /// <summary>When a replacement vehicle is free, based on its reservations.</summary>
    public static class ReplacementAvailability
    {
        public static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

        /// <summary>
        /// The first day from today on that no reservation covers. Reservations that follow each other without a free day
        /// in between are joined, so the result is the day the vehicle really comes back.
        /// </summary>
        public static DateOnly FirstFreeDay(IEnumerable<ReplacementVehicleReservation> reservations)
        {
            var day = Today;
            // A vehicle returned on the day it was taken never took a whole day.
            foreach (var reservation in reservations.Where(r => r.LastDay >= day && r.LastDay >= r.DateFrom).OrderBy(r => r.DateFrom))
            {
                if (reservation.DateFrom > day)
                {
                    break;
                }
                day = reservation.LastDay.AddDays(1);
            }
            return day;
        }

        public static bool IsAvailableToday(IEnumerable<ReplacementVehicleReservation> reservations)
        {
            return FirstFreeDay(reservations) == Today;
        }
    }
}
