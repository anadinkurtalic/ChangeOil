namespace ChangeOil.Model.Responses
{
    public class ServiceCategoryResponse
    {
        public int Id { get; set; }

        /// <summary>Name in the language of the request (English or Bosnian).</summary>
        public string Name { get; set; } = string.Empty;

        public string NameEn { get; set; } = string.Empty;
        public string NameBs { get; set; } = string.Empty;
    }
}
