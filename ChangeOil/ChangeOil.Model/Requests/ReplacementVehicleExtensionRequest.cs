namespace ChangeOil.Model.Requests
{
    /// <summary>A later return day for the replacement vehicle of a repair that takes longer than planned.</summary>
    public class ReplacementVehicleExtensionRequest
    {
        public DateOnly DateTo { get; set; }
    }
}
