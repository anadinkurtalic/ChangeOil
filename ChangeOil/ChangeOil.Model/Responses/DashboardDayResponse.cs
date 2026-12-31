namespace ChangeOil.Model.Responses
{
    public class DashboardDayResponse
    {
        /// <summary>1 = Monday ... 6 = Saturday (workshops do not work on Sundays).</summary>
        public int DayOfWeek { get; set; }
        public int ThisWeek { get; set; }
        public int LastWeek { get; set; }
    }
}
