namespace ChangeOil.Model.Responses
{
    /// <summary>
    /// Business report of a workshop for a period: money received, finished work, work by service and the most used parts.
    /// Amounts are in KM.
    /// </summary>
    public class ReportResponse
    {
        public string WorkshopName { get; set; } = string.Empty;

        /// <summary>Where the report was sent the last time, offered again when sending.</summary>
        public string? AccountantEmail { get; set; }
        public DateOnly DateFrom { get; set; }
        public DateOnly DateTo { get; set; }

        /// <summary>Payments received in the period, in cash and with PayPal.</summary>
        public decimal Earnings { get; set; }
        public decimal EarningsCash { get; set; }
        public decimal EarningsPayPal { get; set; }

        /// <summary>Repairs finished in the period and what they cost (labour + parts).</summary>
        public int FinishedRepairs { get; set; }
        public decimal LabourTotal { get; set; }
        public decimal PartsTotal { get; set; }
        public decimal RepairsTotal { get; set; }
        public decimal AverageRepairPrice { get; set; }

        /// <summary>From the start to the end of a repair, in days.</summary>
        public double AverageDurationDays { get; set; }

        /// <summary>Repairs finished in the period that are not paid yet.</summary>
        public int UnpaidRepairs { get; set; }
        public decimal UnpaidAmount { get; set; }

        /// <summary>Highest amount first.</summary>
        public List<ReportServiceResponse> Services { get; set; } = new();

        /// <summary>The ten most used parts, highest quantity first.</summary>
        public List<ReportPartResponse> Parts { get; set; } = new();
    }
}
