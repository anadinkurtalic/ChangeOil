namespace ChangeOil.Model.SearchObjects
{
    public class ClientSearch : BaseSearchObject
    {
        /// <summary>Search by name, email, phone or license plate (partial match).</summary>
        public string? Text { get; set; }
    }
}
