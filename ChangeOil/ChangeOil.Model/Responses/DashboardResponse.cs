namespace ChangeOil.Model.Responses
{
    /// <summary>
    /// The most important numbers of a workshop. Monthly numbers count from the first day of the month until now and are
    /// compared with the same days of the previous month, so the comparison is fair on any day of the month.
    /// </summary>
    public class DashboardResponse
    {
        /// <summary>Payments received this month, in KM.</summary>
        public decimal Earnings { get; set; }

        /// <summary>Change in percent compared with the same period of the previous month; empty when there is nothing to compare with.</summary>
        public double? EarningsChangePercent { get; set; }

        /// <summary>Appointments (not cancelled) this month.</summary>
        public int Appointments { get; set; }
        public double? AppointmentsChangePercent { get; set; }

        /// <summary>Vehicles in the workshop now (repairs in progress or waiting for parts).</summary>
        public int VehiclesInWorkshop { get; set; }

        /// <summary>Clients whose first appointment in this workshop is this month.</summary>
        public int NewClients { get; set; }
        public double? NewClientsChangePercent { get; set; }

        /// <summary>Appointments per working day (Monday to Saturday) of this week and of the previous week.</summary>
        public List<DashboardDayResponse> Days { get; set; } = new();
    }
}
