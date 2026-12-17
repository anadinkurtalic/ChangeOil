namespace ChangeOil.Model.Requests
{
    public class CityUpdateRequest
    {
        public string Name { get; set; } = string.Empty;

        public int CountryId { get; set; }
    }
}
