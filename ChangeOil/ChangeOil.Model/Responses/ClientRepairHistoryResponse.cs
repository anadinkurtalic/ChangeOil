using ChangeOil.Model.Enums;

namespace ChangeOil.Model.Responses
{
    /// <summary>What was done on a vehicle during one visit and which parts were built in.</summary>
    public class ClientRepairHistoryResponse
    {
        public int RepairId { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string ProblemDescription { get; set; } = string.Empty;
        public RepairStatus Status { get; set; }
        public decimal TotalPrice { get; set; }

        /// <summary>E.g. "Filter ulja × 1".</summary>
        public List<string> Parts { get; set; } = new();
    }
}
