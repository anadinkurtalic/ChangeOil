namespace ChangeOil.Model.Responses
{
    public class PartResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? PartNumber { get; set; }
        public decimal Price { get; set; }
    }
}
