namespace ChangeOil.Model.Requests
{
    /// <summary>The workshop sets the price of the work when the repair is done.</summary>
    public class RepairFinishRequest
    {
        /// <summary>Price of the work in KM, without parts.</summary>
        public decimal LabourPrice { get; set; }
    }
}
